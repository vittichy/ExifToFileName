namespace ExifToFileName
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            TCMain = new System.Windows.Forms.TabControl();
            TPFilenames = new System.Windows.Forms.TabPage();
            CBMoveDuplicates = new System.Windows.Forms.CheckBox();
            CBMoveMode = new System.Windows.Forms.CheckBox();
            TBDupSubFolder = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            TBForepart = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            BGo = new System.Windows.Forms.Button();
            SPDestination = new UCtrlSelectPath();
            SPSource = new UCtrlSelectPath();
            TPAdvanced = new System.Windows.Forms.TabPage();
            GBVariables = new System.Windows.Forms.GroupBox();
            LBVariables = new System.Windows.Forms.ListBox();
            GBNoExif = new System.Windows.Forms.GroupBox();
            TBNoExifFilename = new System.Windows.Forms.TextBox();
            GBExifFilenames = new System.Windows.Forms.GroupBox();
            CBIgnoreSubfolder = new System.Windows.Forms.CheckBox();
            TBExifFilename = new System.Windows.Forms.TextBox();
            CBCreateDaySubDirectory = new System.Windows.Forms.CheckBox();
            TPLog = new System.Windows.Forms.TabPage();
            groupBox2 = new System.Windows.Forms.GroupBox();
            CBShowErrorLog = new System.Windows.Forms.CheckBox();
            TCMain.SuspendLayout();
            TPFilenames.SuspendLayout();
            TPAdvanced.SuspendLayout();
            GBVariables.SuspendLayout();
            GBNoExif.SuspendLayout();
            GBExifFilenames.SuspendLayout();
            TPLog.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // TCMain
            // 
            TCMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TCMain.Controls.Add(TPFilenames);
            TCMain.Controls.Add(TPAdvanced);
            TCMain.Controls.Add(TPLog);
            TCMain.Location = new System.Drawing.Point(12, 19);
            TCMain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TCMain.Name = "TCMain";
            TCMain.SelectedIndex = 0;
            TCMain.Size = new System.Drawing.Size(823, 252);
            TCMain.TabIndex = 0;
            // 
            // TPFilenames
            // 
            TPFilenames.BackColor = System.Drawing.SystemColors.Control;
            TPFilenames.Controls.Add(CBMoveDuplicates);
            TPFilenames.Controls.Add(CBMoveMode);
            TPFilenames.Controls.Add(TBDupSubFolder);
            TPFilenames.Controls.Add(label3);
            TPFilenames.Controls.Add(TBForepart);
            TPFilenames.Controls.Add(label1);
            TPFilenames.Controls.Add(BGo);
            TPFilenames.Controls.Add(SPDestination);
            TPFilenames.Controls.Add(SPSource);
            TPFilenames.Location = new System.Drawing.Point(4, 29);
            TPFilenames.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPFilenames.Name = "TPFilenames";
            TPFilenames.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPFilenames.Size = new System.Drawing.Size(815, 219);
            TPFilenames.TabIndex = 0;
            TPFilenames.Text = "Paths";
            // 
            // CBMoveDuplicates
            // 
            CBMoveDuplicates.AutoSize = true;
            CBMoveDuplicates.Location = new System.Drawing.Point(151, 95);
            CBMoveDuplicates.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CBMoveDuplicates.Name = "CBMoveDuplicates";
            CBMoveDuplicates.Size = new System.Drawing.Size(180, 24);
            CBMoveDuplicates.TabIndex = 102;
            CBMoveDuplicates.Text = "Copy\\Move duplicates";
            CBMoveDuplicates.UseVisualStyleBackColor = true;
            CBMoveDuplicates.CheckedChanged += CBMoveDuplicates_CheckedChanged;
            // 
            // CBMoveMode
            // 
            CBMoveMode.AutoSize = true;
            CBMoveMode.Location = new System.Drawing.Point(16, 95);
            CBMoveMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CBMoveMode.Name = "CBMoveMode";
            CBMoveMode.Size = new System.Drawing.Size(111, 24);
            CBMoveMode.TabIndex = 101;
            CBMoveMode.Text = "Move mode";
            CBMoveMode.UseVisualStyleBackColor = true;
            // 
            // TBDupSubFolder
            // 
            TBDupSubFolder.Location = new System.Drawing.Point(151, 129);
            TBDupSubFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TBDupSubFolder.Name = "TBDupSubFolder";
            TBDupSubFolder.Size = new System.Drawing.Size(223, 27);
            TBDupSubFolder.TabIndex = 20;
            TBDupSubFolder.Text = "_duplicates";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(12, 134);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(146, 20);
            label3.TabIndex = 14;
            label3.Text = "Duplicates subfolder";
            // 
            // TBForepart
            // 
            TBForepart.Location = new System.Drawing.Point(151, 172);
            TBForepart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TBForepart.Name = "TBForepart";
            TBForepart.Size = new System.Drawing.Size(223, 27);
            TBForepart.TabIndex = 30;
            TBForepart.Text = "Forepart";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 178);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(127, 20);
            label1.TabIndex = 10;
            label1.Text = "Filename forepart";
            // 
            // BGo
            // 
            BGo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            BGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 238);
            BGo.Location = new System.Drawing.Point(571, 101);
            BGo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            BGo.Name = "BGo";
            BGo.Size = new System.Drawing.Size(233, 101);
            BGo.TabIndex = 100;
            BGo.Text = "Go";
            BGo.UseVisualStyleBackColor = true;
            BGo.Click += BGo_Click;
            // 
            // SPDestination
            // 
            SPDestination.Caption = "Destination";
            SPDestination.CaptionTextAlign = System.Drawing.ContentAlignment.TopLeft;
            SPDestination.CaptionWidth = 66;
            SPDestination.Location = new System.Drawing.Point(8, 54);
            SPDestination.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            SPDestination.Name = "SPDestination";
            SPDestination.RootFolder = System.Environment.SpecialFolder.MyComputer;
            SPDestination.SelectedFolder = "";
            SPDestination.ShowNewFolderButton = false;
            SPDestination.Size = new System.Drawing.Size(796, 31);
            SPDestination.TabIndex = 1;
            SPDestination.OnSelectedFolderChange += SPDestination_OnSelectedFolderChange;
            // 
            // SPSource
            // 
            SPSource.Caption = "Source";
            SPSource.CaptionTextAlign = System.Drawing.ContentAlignment.TopLeft;
            SPSource.CaptionWidth = 66;
            SPSource.Location = new System.Drawing.Point(8, 12);
            SPSource.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            SPSource.Name = "SPSource";
            SPSource.RootFolder = System.Environment.SpecialFolder.MyComputer;
            SPSource.SelectedFolder = "";
            SPSource.ShowNewFolderButton = false;
            SPSource.Size = new System.Drawing.Size(796, 31);
            SPSource.TabIndex = 0;
            SPSource.OnSelectedFolderChange += SPSource_OnSelectedFolderChange;
            // 
            // TPAdvanced
            // 
            TPAdvanced.BackColor = System.Drawing.SystemColors.Control;
            TPAdvanced.Controls.Add(GBVariables);
            TPAdvanced.Controls.Add(GBNoExif);
            TPAdvanced.Controls.Add(GBExifFilenames);
            TPAdvanced.Location = new System.Drawing.Point(4, 29);
            TPAdvanced.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPAdvanced.Name = "TPAdvanced";
            TPAdvanced.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPAdvanced.Size = new System.Drawing.Size(815, 219);
            TPAdvanced.TabIndex = 1;
            TPAdvanced.Text = "Advanced";
            // 
            // GBVariables
            // 
            GBVariables.Anchor = System.Windows.Forms.AnchorStyles.None;
            GBVariables.Controls.Add(LBVariables);
            GBVariables.Location = new System.Drawing.Point(653, 15);
            GBVariables.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBVariables.Name = "GBVariables";
            GBVariables.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBVariables.Size = new System.Drawing.Size(148, 181);
            GBVariables.TabIndex = 13;
            GBVariables.TabStop = false;
            GBVariables.Text = "Variables";
            // 
            // LBVariables
            // 
            LBVariables.FormattingEnabled = true;
            LBVariables.Items.AddRange(new object[] { "%forepart%", "%year%", "%month%", "%day%", "%hour%", "%minute%", "%second%", "%number%", "%noexifnumber%", "%dayname%", "%daynameshort%", "%equip1%", "%equipfull%" });
            LBVariables.Location = new System.Drawing.Point(8, 29);
            LBVariables.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            LBVariables.Name = "LBVariables";
            LBVariables.Size = new System.Drawing.Size(131, 144);
            LBVariables.TabIndex = 50;
            LBVariables.SelectedIndexChanged += LBVariables_SelectedIndexChanged;
            LBVariables.MouseDown += LBVariables_MouseDown;
            // 
            // GBNoExif
            // 
            GBNoExif.Controls.Add(TBNoExifFilename);
            GBNoExif.Location = new System.Drawing.Point(8, 125);
            GBNoExif.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBNoExif.Name = "GBNoExif";
            GBNoExif.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBNoExif.Size = new System.Drawing.Size(637, 72);
            GBNoExif.TabIndex = 12;
            GBNoExif.TabStop = false;
            GBNoExif.Text = "No exif filename";
            // 
            // TBNoExifFilename
            // 
            TBNoExifFilename.AllowDrop = true;
            TBNoExifFilename.Location = new System.Drawing.Point(9, 29);
            TBNoExifFilename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TBNoExifFilename.Name = "TBNoExifFilename";
            TBNoExifFilename.Size = new System.Drawing.Size(619, 27);
            TBNoExifFilename.TabIndex = 40;
            TBNoExifFilename.Text = "NoExifInfo_%noexifnumber%_%number%";
            TBNoExifFilename.DragDrop += TBExifFilename_DragDrop;
            TBNoExifFilename.DragEnter += TBExifFilename_DragEnter;
            // 
            // GBExifFilenames
            // 
            GBExifFilenames.Controls.Add(CBIgnoreSubfolder);
            GBExifFilenames.Controls.Add(TBExifFilename);
            GBExifFilenames.Controls.Add(CBCreateDaySubDirectory);
            GBExifFilenames.Location = new System.Drawing.Point(8, 9);
            GBExifFilenames.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBExifFilenames.Name = "GBExifFilenames";
            GBExifFilenames.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            GBExifFilenames.Size = new System.Drawing.Size(637, 106);
            GBExifFilenames.TabIndex = 11;
            GBExifFilenames.TabStop = false;
            GBExifFilenames.Text = "Exif filename";
            // 
            // CBIgnoreSubfolder
            // 
            CBIgnoreSubfolder.AutoSize = true;
            CBIgnoreSubfolder.Location = new System.Drawing.Point(252, 69);
            CBIgnoreSubfolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CBIgnoreSubfolder.Name = "CBIgnoreSubfolder";
            CBIgnoreSubfolder.Size = new System.Drawing.Size(208, 24);
            CBIgnoreSubfolder.TabIndex = 30;
            CBIgnoreSubfolder.Text = "Ignore original sub-folders";
            CBIgnoreSubfolder.UseVisualStyleBackColor = true;
            // 
            // TBExifFilename
            // 
            TBExifFilename.AllowDrop = true;
            TBExifFilename.Location = new System.Drawing.Point(9, 29);
            TBExifFilename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TBExifFilename.Name = "TBExifFilename";
            TBExifFilename.Size = new System.Drawing.Size(619, 27);
            TBExifFilename.TabIndex = 10;
            TBExifFilename.Text = "%forepart%_%year%%month%%day%_%hour%%minute%%second%";
            TBExifFilename.DragDrop += TBExifFilename_DragDrop;
            TBExifFilename.DragEnter += TBExifFilename_DragEnter;
            // 
            // CBCreateDaySubDirectory
            // 
            CBCreateDaySubDirectory.AutoSize = true;
            CBCreateDaySubDirectory.Checked = true;
            CBCreateDaySubDirectory.CheckState = System.Windows.Forms.CheckState.Checked;
            CBCreateDaySubDirectory.Location = new System.Drawing.Point(9, 69);
            CBCreateDaySubDirectory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CBCreateDaySubDirectory.Name = "CBCreateDaySubDirectory";
            CBCreateDaySubDirectory.Size = new System.Drawing.Size(192, 24);
            CBCreateDaySubDirectory.TabIndex = 20;
            CBCreateDaySubDirectory.Text = "Create DAY subdirectory";
            CBCreateDaySubDirectory.UseVisualStyleBackColor = true;
            // 
            // TPLog
            // 
            TPLog.BackColor = System.Drawing.SystemColors.Control;
            TPLog.Controls.Add(groupBox2);
            TPLog.Location = new System.Drawing.Point(4, 29);
            TPLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPLog.Name = "TPLog";
            TPLog.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            TPLog.Size = new System.Drawing.Size(815, 219);
            TPLog.TabIndex = 3;
            TPLog.Text = "Error log";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(CBShowErrorLog);
            groupBox2.Location = new System.Drawing.Point(8, 6);
            groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBox2.Size = new System.Drawing.Size(268, 201);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Logging";
            // 
            // CBShowErrorLog
            // 
            CBShowErrorLog.AutoSize = true;
            CBShowErrorLog.Location = new System.Drawing.Point(8, 29);
            CBShowErrorLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CBShowErrorLog.Name = "CBShowErrorLog";
            CBShowErrorLog.Size = new System.Drawing.Size(129, 24);
            CBShowErrorLog.TabIndex = 0;
            CBShowErrorLog.Text = "Show error log";
            CBShowErrorLog.UseVisualStyleBackColor = true;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(848, 282);
            Controls.Add(TCMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Exif to filename";
            FormClosed += FrmMain_FormClosed;
            TCMain.ResumeLayout(false);
            TPFilenames.ResumeLayout(false);
            TPFilenames.PerformLayout();
            TPAdvanced.ResumeLayout(false);
            GBVariables.ResumeLayout(false);
            GBNoExif.ResumeLayout(false);
            GBNoExif.PerformLayout();
            GBExifFilenames.ResumeLayout(false);
            GBExifFilenames.PerformLayout();
            TPLog.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl TCMain;
        private System.Windows.Forms.TabPage TPFilenames;
        private System.Windows.Forms.TabPage TPAdvanced;
        private UCtrlSelectPath SPDestination;
        private UCtrlSelectPath SPSource;
        private System.Windows.Forms.GroupBox GBVariables;
        private System.Windows.Forms.ListBox LBVariables;
        private System.Windows.Forms.GroupBox GBNoExif;
        private System.Windows.Forms.TextBox TBNoExifFilename;
        private System.Windows.Forms.GroupBox GBExifFilenames;
        private System.Windows.Forms.TextBox TBExifFilename;
        private System.Windows.Forms.CheckBox CBCreateDaySubDirectory;
        private System.Windows.Forms.Button BGo;
        private System.Windows.Forms.TextBox TBForepart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage TPLog;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox CBShowErrorLog;
        private System.Windows.Forms.CheckBox CBIgnoreSubfolder;
        private System.Windows.Forms.TextBox TBDupSubFolder;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox CBMoveMode;
        private System.Windows.Forms.CheckBox CBMoveDuplicates;
    }
}

