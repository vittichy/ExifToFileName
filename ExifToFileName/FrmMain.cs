/*
 
 * 2007-07
 *  - zda se funkcni :-)
 * 
 * 2007-08 
 *  - bylo by potreba pridant promennou %millisecond% - pri foceni na seriove snimky se bezne vejde vic fotek do sekundy,
 *    ale fotak udava v exifu maximalne sekundy :-/  
 * 
 * 2007
 *  [+] pridany promenne %dayname% a %daynameshort%
 * 
 * 2009-12
 *  [+] pouzit BackgroundWorker, funkcionalita presunuta do druheho formu
 *  [*] Vt* tridy presunuty natvrdo do tohoto projektu
 *  [+] spatne jpeg soubory, co nejdou nacist, skladam do adresare !bad_files!
 *  
 * 2010-01
 *  [-] !!! zapomenute zpomaleni ve smycce backgroundworkera !!
 *  [+] pridano zobrazovani logu s chybami pri nacitani JPEGu
 *  [-] vsechny formu pod jednu ikonu 
 *  
 * 2010-07
 *  [-] chyba v rozpoznavani duplicit, pokud jich bylo vice !
 *  [+] duplicity se kopiruji do spec. folderu 
 *  
 * 2014-07
 *  [+] podpora pro NAR soubory, coz je vlastne zip s nekolika snimky z fotaku Nokia Lumia
 *  
 *  
 *  2024-09
 *  [-] vyhodit NAR - je to jen pozustatek od NOKIA telefonu
 *      - budu nacitat jen podporovane typy souboru, ostatni do unknown (TODO co videa?)
 *  
 */

using Microsoft.Win32;
using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Vt.XmlConfig;

namespace ExifToFileName
{
	public partial class FrmMain : Window
	{
		public FrmMain()
		{
			InitializeComponent();
			Title = $"{Assembly.GetExecutingAssembly().GetName().Name} {Assembly.GetExecutingAssembly().GetName().Version}";
			ReadXmlConfig();
			EnableActions();
		}

		private void EnableActions()
		{
			GoButton.IsEnabled = !string.IsNullOrWhiteSpace(SourcePathTextBox.Text)
							  && !string.IsNullOrWhiteSpace(DestinationPathTextBox.Text)
							  && !string.IsNullOrWhiteSpace(NoExifFilenameTextBox.Text)
							  && !string.IsNullOrWhiteSpace(ExifFilenameTextBox.Text)
							  && !string.IsNullOrWhiteSpace(ArchivePathTextBox.Text);
		}

		private void PathTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			EnableActions();
		}

		private void SelectSourceFolder_Click(object sender, RoutedEventArgs e)
		{
			SelectFolder(SourcePathTextBox, "Vyber zdrojovou slozku");
		}

		private void SelectDestinationFolder_Click(object sender, RoutedEventArgs e)
		{
			SelectFolder(DestinationPathTextBox, "Vyber cilovou slozku");
		}

		private void SelectArchiveFolder_Click(object sender, RoutedEventArgs e)
		{
			SelectFolder(ArchivePathTextBox, "Vyber archivni slozku");
        }

        private void ArchivePathTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            EnableActions();
        }

        private void SelectFolder(TextBox target, string title)
		{
			var dialog = new OpenFolderDialog
			{
				Title = title,
				Multiselect = false,
				InitialDirectory = GetExistingDirectory(target.Text)
			};

			if (dialog.ShowDialog(this) == true)
			{
				target.Text = dialog.FolderName;
			}
		}

		private static string GetExistingDirectory(string path)
		{
			if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
			{
				return path;
			}

			return Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);
		}

		private void GoButton_Click(object sender, RoutedEventArgs e)
		{
			var processWindow = new FrmBGProcess();
			processWindow.ShowDialog(this, CreateLink());
		}

		private LinkClass CreateLink()
		{
			return new LinkClass(
				SourcePathTextBox.Text.Trim(),
				DestinationPathTextBox.Text.Trim(),
				ForepartTextBox.Text,
				ExifFilenameTextBox.Text,
				NoExifFilenameTextBox.Text,
				DuplicateSubfolderTextBox.Text.Trim(),
				MoveModeCheckBox.IsChecked == true,
				MoveDuplicatesCheckBox.IsChecked == true,
				CreateDaySubDirectoryCheckBox.IsChecked == true,
				ShowErrorLogCheckBox.IsChecked == true,
				IgnoreSubfolderCheckBox.IsChecked == true,
				ArchivePathTextBox.Text.Trim());
		}

		private string GetXmlCfgFileName()
		{
			return AppDomain.CurrentDomain.FriendlyName + ".cfg.xml";
		}

		private void ReadXmlConfig()
		{
			XmlConfig config = new XmlConfig();
			config.Load(GetXmlCfgFileName());

			SourcePathTextBox.Text = config.GetString("SourcePath", SourcePathTextBox.Text);
			DestinationPathTextBox.Text = config.GetString("DestinationPath", DestinationPathTextBox.Text);
			ArchivePathTextBox.Text = config.GetString("ArchivePath", ArchivePathTextBox.Text);
			ForepartTextBox.Text = config.GetString("Forepart", ForepartTextBox.Text);
			ExifFilenameTextBox.Text = config.GetString("ExifFilename", ExifFilenameTextBox.Text);
			NoExifFilenameTextBox.Text = config.GetString("NoExifFilename", NoExifFilenameTextBox.Text);
			CreateDaySubDirectoryCheckBox.IsChecked = config.GetBool("CreateDaySubDirectory", true);
			IgnoreSubfolderCheckBox.IsChecked = config.GetBool("IgnoreSubfolder", true);
			ShowErrorLogCheckBox.IsChecked = config.GetBool("CBShowErrorLog", true);
			DuplicateSubfolderTextBox.Text = config.GetString("DupSubFolder", DuplicateSubfolderTextBox.Text);
			MoveModeCheckBox.IsChecked = config.GetBool("MoveMode", MoveModeCheckBox.IsChecked == true);
			MoveDuplicatesCheckBox.IsChecked = config.GetBool("MoveDuplicates", MoveDuplicatesCheckBox.IsChecked == true);

			MoveDuplicatesCheckBox_Changed(this, new RoutedEventArgs());
		}

		private void SaveXmlConfig()
		{
			XmlConfig config = new XmlConfig();
			config.Load(GetXmlCfgFileName());

			var crcFileNode = config.FindNode("CRCFile");
			crcFileNode?.ParentNode?.RemoveChild(crcFileNode);

			config.SetString("SourcePath", SourcePathTextBox.Text.Trim());
			config.SetString("DestinationPath", DestinationPathTextBox.Text.Trim());
			config.SetString("ArchivePath", ArchivePathTextBox.Text.Trim());
			config.SetString("Forepart", ForepartTextBox.Text.Trim());
			config.SetString("ExifFilename", ExifFilenameTextBox.Text.Trim());
			config.SetString("NoExifFilename", NoExifFilenameTextBox.Text.Trim());
			config.SetBool("CreateDaySubDirectory", CreateDaySubDirectoryCheckBox.IsChecked == true);
			config.SetBool("CBShowErrorLog", ShowErrorLogCheckBox.IsChecked == true);
			config.SetBool("IgnoreSubfolder", IgnoreSubfolderCheckBox.IsChecked == true);
			config.SetString("DupSubFolder", DuplicateSubfolderTextBox.Text.Trim());
			config.SetBool("MoveMode", MoveModeCheckBox.IsChecked == true);
			config.SetBool("MoveDuplicates", MoveDuplicatesCheckBox.IsChecked == true);

			config.Save(GetXmlCfgFileName());
		}

		private void FrmMain_Closed(object sender, EventArgs e)
		{
			SaveXmlConfig();
		}

		private void MoveDuplicatesCheckBox_Changed(object sender, RoutedEventArgs e)
		{
			DuplicateSubfolderTextBox.IsEnabled = MoveDuplicatesCheckBox.IsChecked == true;
		}

		private void VariablesListBox_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			if (e.LeftButton != MouseButtonState.Pressed || VariablesListBox.SelectedItem == null)
			{
				return;
			}

			string variable = VariablesListBox.SelectedItem is ListBoxItem item
				? item.Content?.ToString()
				: VariablesListBox.SelectedItem.ToString();

			if (!string.IsNullOrWhiteSpace(variable))
			{
				DragDrop.DoDragDrop(VariablesListBox, variable, DragDropEffects.Copy);
			}
		}

		private void FilenameTextBox_DragOver(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.Text))
			{
				e.Effects = DragDropEffects.Copy;
			}
			else
			{
				e.Effects = DragDropEffects.None;
			}

			e.Handled = true;
		}

		private void FilenameTextBox_Drop(object sender, DragEventArgs e)
		{
			if (!e.Data.GetDataPresent(DataFormats.Text))
			{
				return;
			}

			if (sender is TextBox textBox)
			{
				textBox.Text += e.Data.GetData(DataFormats.Text)?.ToString() ?? string.Empty;
				textBox.CaretIndex = textBox.Text.Length;
			}

			e.Handled = true;
		}
	}
}