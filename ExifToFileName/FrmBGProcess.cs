using MetadataExtractor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Vt.Common;


namespace ExifToFileName
{
    public partial class FrmBGProcess : Window
    {
        private const string DefaultProcessTitle = "Process ...";
        private const string ArchiveCrcTitle = "Calculating archive CRC";
        private const string ProcessLogFileName = "ExifToFileName.log.txt";

        public static readonly DependencyProperty ProcessTitleProperty = DependencyProperty.Register(
            nameof(ProcessTitle),
            typeof(string),
            typeof(FrmBGProcess),
            new PropertyMetadata(DefaultProcessTitle, OnProcessTitleChanged));

        public string ProcessTitle
        {
            get => (string)GetValue(ProcessTitleProperty);
            set => SetValue(ProcessTitleProperty, value);
        }

        private static void OnProcessTitleChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is FrmBGProcess window)
            {
                window.Title = e.NewValue as string ?? string.Empty;
            }
        }

        private readonly BackgroundWorker _worker;
        private LinkClass LinkParams;

        /// <summary>
        /// Seznam chyb pri nacitani JPEGu
        /// </summary>
        private string ErrorLog = "";

        /// <summary>
        /// Vyhledavani duplicit
        /// </summary>
        List<FileProp> CRCList = new List<FileProp>();

        private sealed class ProcessProgressState
        {
            public bool IsArchiveCrcPhase { get; }
            public string Message { get; }

            public ProcessProgressState(bool isArchiveCrcPhase, string message)
            {
                IsArchiveCrcPhase = isArchiveCrcPhase;
                Message = message;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        public FrmBGProcess()
        {
            InitializeComponent();
            ProcessTitle = DefaultProcessTitle;
            LProcessMessage.Text = "";

            _worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };
            _worker.DoWork += BGWorker_DoWork;
            _worker.ProgressChanged += BGWorker_ProgressChanged;
            _worker.RunWorkerCompleted += BGWorker_RunWorkerCompleted;
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////
        //
        public void ShowDialog(Window owner, LinkClass linkParams)
        {
            LinkParams = linkParams;
            Owner = owner;
            ShowDialog();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // zobrazeni formu = start procesu
        //
        private void FrmBGProcess_Loaded(object sender, RoutedEventArgs e)
        {
            _worker.RunWorkerAsync();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // hlaseni o postupu procesu
        //
        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            // TODO CheckPaths(LinkParams.SourceRoot, LinkParams.DestinationRoot);

            // zkratka na aktualne rozhety BGWorker
            BackgroundWorker AWorker = (sender as BackgroundWorker);

            // metoda nemusi byt zabalena v try-catch ->
            // If the operation raises an exception that your code does not handle, the BackgroundWorker 
            // catches the exception and passes it into the RunWorkerCompleted event handler, where it is 
            // exposed as the Error property of System.ComponentModel..::.RunWorkerCompletedEventArgs. If 
            // you are running under the Visual Studio debugger, the debugger will break at the point in 
            // the DoWork event handler where the unhandled exception was raised. If you have more than one 
            // BackgroundWorker, you should not reference any of them directly, as this would couple your 
            // DoWork event handler to a specific instance of BackgroundWorker. Instead, you should access 
            // your BackgroundWorker by casting the sender parameter in your DoWork event handler.

			LinkParams.ArchiveCrcs = CalculateArchiveCrcs(AWorker, e);
			if (e.Cancel)
			{
				return;
			}

			// nacteni seznamu souboru
			AWorker.ReportProgress(0, new ProcessProgressState(false, "Searching for source files..."));

			// seznam adresaru, koncicich mezerami ... ty .net neumi zpracovat :-/ otrimuje je a pak hlasi, ze neexistuji :-)
			var ErrorPaths = new List<string>();
            var Files = VtIO.GetAllFilesEx(LinkParams.SourceRoot, "*.*", ref ErrorPaths); 
			if (ErrorPaths.Count > 0)
			{
				foreach (string err in ErrorPaths)
				{ }
			}

            DateTime StartTime = DateTime.Now;

            // seznam jiz vygenerovanych jmen souboru - napr. nektere fotky maji blby exif datum 1.1.1900 a jsou-li ve stejnem 
            // adresari, tak by se soubory prepisovaly (meli by vygenerovany stejny jmeno), tak si je musim pamatovat a pripadne
            // k nim neco pridam
            ArrayList PicFileNames = new ArrayList();
            int PicCount = 0;
            int NoExifCount = 0;

            // proces nad vsemi soubory
            int i = 0;
            foreach (string FileName in Files)
            {
                i++;

                // TODO check known filetype (JPEG, HEIC???...)

                // zpracovani 1.souboru normalniho Jpeg apod souboru
                ProccessFile(
                            FileName, 
                            LinkParams.SourceRoot,
                            LinkParams.DestinationRoot,
                            LinkParams.Forepart,
                            LinkParams.ExifKey,
                            LinkParams.NoExifKey,
                            LinkParams.DupFolder,
                            LinkParams.MoveMode,
                            LinkParams.MoveDuplicates,
                            LinkParams.CreateDayDirectory,
                            LinkParams.IgnoreSubfolder,
                            ref PicCount, ref NoExifCount, ref PicFileNames, ref ErrorLog);

                int Ratio = CalculatePhaseProgress(i, Files.Count);
                AWorker.ReportProgress(Ratio, new ProcessProgressState(false, UserMsg(FileName, Files.Count, i, NoExifCount, StartTime, Ratio)));

                // nebyl zmacknut cancel ??
                if (AWorker.CancellationPending)
                {
                    e.Cancel = true;
                    break;
                }
            }

            if (Files.Count == 0)
            {
                AWorker.ReportProgress(100, new ProcessProgressState(false, "No source files found."));
            }
        }


        private Dictionary<string, long> CalculateArchiveCrcs(BackgroundWorker worker, DoWorkEventArgs e)
        {
            var archiveCrcs = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            string archiveRoot = LinkParams.ArchiveRoot;

            if (string.IsNullOrWhiteSpace(archiveRoot) || !System.IO.Directory.Exists(archiveRoot))
            {
                throw new DirectoryNotFoundException("Archive folder does not exist: " + archiveRoot);
            }

            worker.ReportProgress(0, new ProcessProgressState(true, "Scanning archive files for CRC..."));

            var errorPaths = new List<string>();
            List<string> files;
            try
            {
                files = VtIO.GetAllFilesEx(archiveRoot, "*.*", ref errorPaths);
            }
            catch (Exception ex)
            {
                throw new IOException("Unable to scan archive folder: " + archiveRoot, ex);
            }

            foreach (string errorPath in errorPaths)
            {
                AddErrorLog(ref ErrorLog, errorPath, new IOException("Archive path could not be accessed."));
            }

            int reportEvery = Math.Max(1, files.Count / 100);

            for (int i = 0; i < files.Count; i++)
            {
                if (worker.CancellationPending)
                {
                    e.Cancel = true;
                    return archiveCrcs;
                }

                string fileName = files[i];
                string fullPath = Path.GetFullPath(fileName);
                try
                {
                    archiveCrcs[fullPath] = Vt.Adler32.FileChecksum(fullPath);
                }
                catch (Exception ex)
                {
                    AddErrorLog(ref ErrorLog, fileName, ex);
                }

                int ratio = CalculatePhaseProgress(i + 1, files.Count);
                if (i == 0 || i == files.Count - 1 || i % reportEvery == 0)
                {
                    string relativeFileName = Path.GetRelativePath(Path.GetFullPath(archiveRoot), fullPath);
                    worker.ReportProgress(ratio, new ProcessProgressState(true, $"[{i + 1}/{files.Count}] ({ratio}%) ... {relativeFileName}"));
                }
            }

            if (files.Count == 0)
            {
                worker.ReportProgress(100, new ProcessProgressState(true, "Archive contains no files."));
            }
            else
            {
                worker.ReportProgress(100, new ProcessProgressState(true, "Archive CRC complete: " + archiveCrcs.Count + " file(s)."));
            }

            return archiveCrcs;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // hlaseni o postupu procesu
        //
        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (e.UserState is ProcessProgressState progressState)
            {
                ProcessTitle = progressState.IsArchiveCrcPhase
                    ? ArchiveCrcTitle
                    : DefaultProcessTitle;

                PBar.Foreground = progressState.IsArchiveCrcPhase
                    ? System.Windows.Media.Brushes.Orange
                    : System.Windows.Media.Brushes.Green;

                LProcessMessage.Text = progressState.Message;
            }

            // procenta => omezeni proti preteceni
            if (e.ProgressPercentage > PBar.Maximum)
                PBar.Value = PBar.Maximum;
            else 
                PBar.Value = e.ProgressPercentage;

            // hlaseni v labelu pod progressbarem
            if (e.UserState is string)
                if (!string.IsNullOrEmpty(e.UserState as string))
                    LProcessMessage.Text = (string)e.UserState;

            // LProcessMessage.Text = this.Handle.ToString();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // konec behu vlakna - prerusenni, vyjimka nebo opravdovy konec
        //
        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled) {
                MessageBox.Show(this, "The task has been cancelled.", "Status", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (e.Error != null)
            {
                MessageBox.Show(this, "Details: " + Environment.NewLine + e.Error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                // zobrazit okno s chybama ?
                if ((LinkParams.ShowErrorLog) && (!string.IsNullOrEmpty(this.ErrorLog)))
                {
                    FrmErrorLog FrmELog = new FrmErrorLog();
                    FrmELog.ShowDialog(this, ErrorLog);
                }
                
                // koncove hlaseni dle toho zda byly nejake chyby v JPEGach
                string Msg;        
                if (string.IsNullOrEmpty(this.ErrorLog))
                {
                    // bez chyb
                    Msg = "   All ok.   ";
                }
                else
                {
                    // nejake chyby
                    Msg = "Ok, but some JPEG errors occurred while processing task.";
                }
                MessageBox.Show(this, Msg, "Status", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            this.Close();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // stop tlacitko
        //
        private void BStop_Click(object sender, RoutedEventArgs e)
        {
            _worker.CancelAsync();
            BStop.IsEnabled = false;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // stop tlacitko
        //
        private string UserMsg(string FileName, int FilesCount, int PicCount, int NoExifCount, DateTime StartTime, int ProgressPercentage)
        {
            TimeSpan elapsed = DateTime.Now - StartTime;
            TimeSpan remaining;
            if (PicCount > 0)
            {
                long remainingTicks = elapsed.Ticks / PicCount * Math.Max(0, FilesCount - PicCount);
                remaining = TimeSpan.FromTicks(remainingTicks);
            }
            else
            {
                remaining = TimeSpan.Zero;
            }

            return string.Format("[{0}/{1}] ({5}%)  Time:{3}  Remaining:{4}   {2}", PicCount, FilesCount, Path.GetFileName(FileName), TimeSpanToStr(elapsed), TimeSpanToStr(remaining), ProgressPercentage);
        }


        private static int CalculatePhaseProgress(int completedCount, int totalCount)
        {
            if (totalCount <= 0)
            {
                return 100;
            }

            double progress = (double)completedCount / totalCount * 100;
            int result = (int)Math.Round(progress, MidpointRounding.AwayFromZero);
            return Math.Max(0, Math.Min(100, result));
        }


        private string TimeSpanToStr(TimeSpan ts)
        {
            string Hours = AddZero(ts.Hours.ToString(), 2);
            string Minutes = AddZero(ts.Minutes.ToString(), 2);
            string Seconds = AddZero(ts.Seconds.ToString(), 2);
            return Hours + ":" + Minutes + ":" + Seconds;
        }

        /// <summary>
        /// Process file
        /// </summary>
        private bool ProccessFile(string SourceFileName,
                                  string SourceRoot,
                                  string DestRoot,
                                  string Forepart,
                                  string ExifKey,
                                  string NoExifKey,
                                  string DupFolder,
                                  bool MoveMode,
                                  bool MoveDuplicate,
                                  bool CBCreateDaySubDirectoryChecked,
                                  bool IgnoreSubfolder,
                                  ref int PicCount,
                                  ref int NoExifCount,
                                  ref ArrayList PicFileNames,
                                  ref string ErrorLog)
        {
            bool loadResult = false; // zda se povedl nacist soubor
            string NewFileName = "";

            // kvuli duplicitam
            FileProp fp = new FileProp(SourceFileName);
            try
            {
                fp.FileSize = new FileInfo(SourceFileName).Length;
                fp.DupCount = FileIsDuplicate(fp);
            }
            catch (Exception ex)
            {
                AddErrorLog(ref ErrorLog, SourceFileName, ex);
            }

            DateTime? exifDate = null;
            string exifEquip;
            try
            {
                var exif = GetExifDateTime(SourceFileName);
                exifDate = exif.date;
                exifEquip = exif.equip;

                if (exifDate.HasValue)
                {
                    NewFileName = MakeExifFileName(ExifKey, Forepart, exifDate.Value, PicCount, NoExifCount, exifEquip, fp.DupCount);
                }
                else
                {
                    NewFileName = MakeExifFileName(NoExifKey, Forepart, DateTime.MinValue, PicCount, NoExifCount, "", fp.DupCount);
                }
                loadResult = true;
            }
            catch (Exception ex)
            {
                NewFileName = Path.GetFileName(SourceFileName);
                AddErrorLog(ref ErrorLog, SourceFileName, ex);
            }

            // koncovka (obsahuje i tecku !)
            string Extension = Path.GetExtension(SourceFileName);
            // stara cesta bez filename
            string OldPath = Path.GetDirectoryName(SourceFileName);

            // novy adresar
            // nebrat v uvahu sub-adresare a fotky sypat jen do day-adresare rovnou pod root ?
            string RelativePath = "";
            string NewPath;
            if (IgnoreSubfolder)
            {
                NewPath = AddSlash(DestRoot);
            }
            else
            {
                RelativePath = Path.GetRelativePath(Path.GetFullPath(SourceRoot), Path.GetFullPath(OldPath));
                if (RelativePath == ".")
                {
                    RelativePath = "";
                }

                NewPath = AddSlash(DestRoot);
                if (!string.IsNullOrWhiteSpace(RelativePath))
                {
                    NewPath = AddSlash(NewPath + RelativePath);
                }
            }

            bool copyToDuplicateFolder = fp.DupCount > 0
                                       && MoveDuplicate
                                       && !string.IsNullOrWhiteSpace(DupFolder);

            if (copyToDuplicateFolder)
            {
                string duplicateFolder = DupFolder.Trim().Trim('\\', '/');
                if (!string.IsNullOrWhiteSpace(duplicateFolder))
                {
                    NewPath = AddSlash(NewPath + duplicateFolder);
                }

                if (CBCreateDaySubDirectoryChecked)
                {
                    if (exifDate.HasValue && exifDate.Value != DateTime.MinValue)
                    {
                        string Year = AddZero(exifDate.Value.Year.ToString(), 4);
                        string Month = AddZero(exifDate.Value.Month.ToString(), 2);
                        string Day = AddZero(exifDate.Value.Day.ToString(), 2);
                        NewPath = AddSlash(NewPath + string.Format("{0}_{1}_{2}", Year, Month, Day));
                    }
                    else if (loadResult)
                    {
                        NewPath = AddSlash(NewPath + "_no_exif");
                    }
                    else
                    {
                        NewPath = AddSlash(NewPath + "_bad_files");
                    }
                }
            }
            else if (CBCreateDaySubDirectoryChecked)
            {
                // tvorit sub-adresare dle jednotlivych dni ??
                string DaySubDir = MakeDaySubDirName(exifDate.HasValue ? exifDate.Value : DateTime.MinValue, loadResult, DupFolder, fp.DupCount);
                NewPath = AddSlash(NewPath + DaySubDir);
            }

            // cele finalni nove filename i s cestou
			string NewFileNameNoExt = AddSlash(NewPath) + NewFileName;
            NewFileName = AddSlash(NewPath) + NewFileName + Extension;

            if (File.Exists(NewFileName))
                NewFileName = GenerateExtendedFileName(NewFileNameNoExt, Extension);

            // Text = NewFileName; => ve vlaknu nejde (neplatna operace mezi procesy)
            if (MoveDuplicate || (fp.DupCount <= 0)) // kopirovat i duplikovane soubory ?? 
            {
                CopyFile(SourceFileName, NewFileName, NewPath, MoveMode);
                AppendProcessLog(DestRoot, SourceFileName, NewFileName, ref ErrorLog);
            }
            PicCount++;
			if (!exifDate.HasValue)
			{
				NoExifCount++;
			}
            PicFileNames.Add(NewFileName);

            // pridam so seznamu CRC - kvuli duplicitnim souboru
            fp.NewFileName = NewFileName;
            CRCList.Add(fp);

            // posilam zpet vysledek nacteni souboru
            return loadResult;
        }

        private (DateTime? date, string equip) GetExifDateTime(string fileName)
        {
            var exif = ImageMetadataReader.ReadMetadata(fileName);
            if (exif == null) return (null, null);

            var exifTags = exif.SelectMany(p => p.Tags)
                                    .Where(p => p.DirectoryName == "Exif SubIFD"
                                             || p.DirectoryName == "Exif IFD0"
                                             || p.DirectoryName == "QuickTime Track Header")
                                        .ToList();
            // 2024:08:15 12:40:04
            var digitizedTag = GetTagDescription(exifTags, "Date/Time Digitized");
            var date = DateTime.TryParseExact(digitizedTag, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) ? result : (DateTime?)null;

            if (!date.HasValue)
            {
                // zkusim rozparsovat divny format z quick time tagu
                // "st led 31 20:02:14 2024"
                var mp4DateTag = GetTagDescription(exifTags, "Created");
                // precod na parsovatelnejsi format
                var quickTime = QuickTimeHeaderTag(mp4DateTag);
                //"MM dd HH:mm:ss yyyy"
                date = DateTime.TryParseExact(quickTime,
                                                   "MM dd HH:mm:ss yyyy",
                                                   CultureInfo.InvariantCulture,
                                                   DateTimeStyles.None,
                                                   out result) ? result : (DateTime?)null;
            }

            var model = GetTagDescription(exifTags, "Model");
            var make = GetTagDescription(exifTags, "Make");
            var equip = $"{make?.Trim()} {model?.Trim()}".Trim();
            return (date, equip);

            string GetTagDescription(List<Tag> exifTagSet, string tagName)
            {
                return exifTagSet?.FirstOrDefault(p => p.Name == tagName)?.Description;
            }
        }

        /// <summary>
        /// Pokus o odstraneni ceskych divnosti z quicktime datoveho tagu
        /// </summary>
        private string QuickTimeHeaderTag(string source)
        {
            if (string.IsNullOrWhiteSpace(source) || source.Length < 4) return null;

            // "st led 31 20:02:14 2024"
            string[] czMohth = { "led", "úno", "bře", "dub", "kvě", "čvn", "čvc", "srp", "zář", "říj", "lis", "pro" };
            
            // vyhodit den v tydnu
            var result = source.Substring(3);

            // nahradit ceskou zkratku mesice za index ... led => 01
            for (int i = 0; i < czMohth.Length; i++)
            {
                if (result.Contains(czMohth[i]))
                {
                    result = result.Replace(czMohth[i], $"{i + 1:D2}");
                    break;
                }
            }
            return result;
        }

        private string GenerateExtendedFileName(string FileName, string Extension)
        {
            string Result = "";
            int i = 1;
            do
            {
                Result = string.Format("{0}.{1}{2}", FileName, i, Extension);
                i++;
            }
            while (File.Exists(Result));
            return Result;
        }

        private string MakeExifFileName(string Key, string Forepart, DateTime Date, int PicNumber, int NoExifNumber, string Equip, int Duplicates) 
        {
            string Year = AddZero(Date.Year.ToString(), 4);
            string Month = AddZero(Date.Month.ToString(), 2);
            string Day = AddZero(Date.Day.ToString(), 2);
            string Hour = AddZero(Date.Hour.ToString(), 2);
            string Min = AddZero(Date.Minute.ToString(), 2);
            string Sec = AddZero(Date.Second.ToString(), 2);
            string PicNum = AddZero(PicNumber.ToString(), 5);
            string NoExNum = AddZero(NoExifNumber.ToString(), 5);
            string DayName = Date.DayOfWeek.ToString();
            string DayNameShort = "";
			if (DayName.Length <= 3)
			{
				DayNameShort = DayName;
			}
			else
			{
				DayNameShort = DayName.Remove(3);
			}

            // vyrobce a model fotaku
            string Equip1 = "";
            string EquipFull = "";
            if (!string.IsNullOrEmpty(Equip))
            {
                Equip1 = Equip.Substring(0, 1);
                EquipFull = Equip;
            }

            string Result = Key;
            Result = Result.Replace(@"%forepart%", Forepart.Trim());
            Result = Result.Replace(@"%year%", Year);
            Result = Result.Replace(@"%month%", Month);
            Result = Result.Replace(@"%day%", Day);
            Result = Result.Replace(@"%hour%", Hour);
            Result = Result.Replace(@"%minute%", Min);
            Result = Result.Replace(@"%second%", Sec);
            Result = Result.Replace(@"%number%", PicNum);
            Result = Result.Replace(@"%noexifnumber%", NoExNum);
            Result = Result.Replace(@"%dayname%", DayName);
            Result = Result.Replace(@"%daynameshort%", DayNameShort);
            Result = Result.Replace(@"%equip1%", Equip1);
            Result = Result.Replace(@"%equipfull%", EquipFull);

            // je to duplicita 
            if (Duplicates > 0)
            {
                Result += "_DUP";
            }

            return Result;
        }

        private string MakeDaySubDirName(DateTime Date, bool LoadResult, string DupFolder, int DupCount)
        {
            if (LoadResult)
            {
                // je-li to duplicita a je-li specifikovan dup folder
                if (!string.IsNullOrEmpty(DupFolder) && (DupCount > 0))
                {
                    return DupFolder;
                }
                else
                {
                    if (Date == DateTime.MinValue)
                        return "_no_exif";
                    else
                    {
                        string Year = AddZero(Date.Year.ToString(), 4);
                        string Month = AddZero(Date.Month.ToString(), 2);
                        string Day = AddZero(Date.Day.ToString(), 2);
                        return string.Format("{0}_{1}_{2}", Year, Month, Day);
                    }
                }
            }
            else
            {
                // jpeg co nejde nacist
                return "_bad_files";
            }
        }


        private string AddZero(string Number, int ZeroCount)
        {
            while (Number.Length < ZeroCount)
            {
                Number = "0" + Number;
            }
            return Number;
        }

        private string AddSlash(string s)
        {
            string Result = s;
            if (Result.Length > 0)
            {
                if (Result[Result.Length - 1] != '\\')
                {
                    Result += '\\';
                }
            }
            return Result;
        }

        private void CopyFile(string SourceFileName, string NewFileName, string NewPath, bool MoveMode)
        {
            if (File.Exists(NewFileName))
            {
                // soubor existuje, tak mu vymazi readonly argumenty, aby se pekne smazat
                File.SetAttributes(NewFileName, FileAttributes.Normal);
            }
            else
            {
                // soubor neexistuje, tak musim predpripravit cesty, ktere nemusi existovat
                System.IO.Directory.CreateDirectory(NewPath);
            }

            if (MoveMode)
            {
                File.Move(SourceFileName, NewFileName);
                RemoveEmptySourceDirectories(Path.GetDirectoryName(SourceFileName), LinkParams.SourceRoot);
            }
            else
            {
                File.Copy(SourceFileName, NewFileName, true);
            }
        }


        private void AppendProcessLog(string destinationRoot, string sourceFileName, string destinationFileName, ref string errorLog)
        {
            string logFileName = "";
            try
            {
                string fullDestinationRoot = Path.GetFullPath(destinationRoot);
                string fullSourceFileName = Path.GetFullPath(sourceFileName);
                string fullDestinationFileName = Path.GetFullPath(destinationFileName);

                System.IO.Directory.CreateDirectory(fullDestinationRoot);
                logFileName = Path.Combine(fullDestinationRoot, ProcessLogFileName);

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                string line = string.Format(CultureInfo.InvariantCulture, "{0} {1} => {2}", timestamp, fullSourceFileName, fullDestinationFileName);
                File.AppendAllText(logFileName, line + Environment.NewLine, new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                AddErrorLog(ref errorLog, string.IsNullOrEmpty(logFileName) ? destinationRoot : logFileName, ex);
            }
        }


        private void RemoveEmptySourceDirectories(string directory, string sourceRoot)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                return;
            }

            string fullSourceRoot = Path.GetFullPath(sourceRoot).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string fullDirectory = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (!fullDirectory.StartsWith(fullSourceRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || fullDirectory.Equals(fullSourceRoot, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                while (!string.IsNullOrWhiteSpace(fullDirectory)
                    && fullDirectory.StartsWith(fullSourceRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                    && fullDirectory != fullSourceRoot)
                {
                    if (System.IO.Directory.EnumerateFileSystemEntries(fullDirectory).Any())
                    {
                        break;
                    }

                    System.IO.Directory.Delete(fullDirectory);
                    fullDirectory = Path.GetDirectoryName(fullDirectory)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }


        private void AddErrorLog(ref string ErrorLog, string FileName, Exception Ex)
        {
            if (!string.IsNullOrEmpty(ErrorLog))
            {
                ErrorLog = ErrorLog + Environment.NewLine + Environment.NewLine;
            }

            ErrorLog = ErrorLog 
                     + "Filename: "          + FileName  + Environment.NewLine
                     + "Exception source: "  + Ex.Source + Environment.NewLine
                     + "Exception message: " + Ex.Message;
        }


        private int FileIsDuplicate(FileProp fp)
        {
            fp.CRC = Vt.Adler32.FileChecksum(fp.OrigFileName);
            int duplicateCount = 0;

            if (LinkParams.ArchiveCrcs != null)
            {
                foreach (var archiveFile in LinkParams.ArchiveCrcs)
                {
                    if (archiveFile.Value != fp.CRC)
                    {
                        continue;
                    }

                    try
                    {
                        if (System.IO.File.Exists(archiveFile.Key)
                            && new FileInfo(archiveFile.Key).Length == fp.FileSize)
                        {
                            duplicateCount++;
                        }
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }
                }
            }

            foreach (FileProp processedFile in CRCList)
            {
                if (processedFile.FileSize != fp.FileSize)
                {
                    continue;
                }

                if (processedFile.CRC <= 0)
                {
                    try
                    {
                        if (System.IO.File.Exists(processedFile.NewFileName))
                        {
                            processedFile.CRC = Vt.Adler32.FileChecksum(processedFile.NewFileName);
                        }
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }
                }

                if (processedFile.CRC == fp.CRC)
                {
                    duplicateCount++;
                }
            }

            return duplicateCount;
        }







    }
}
