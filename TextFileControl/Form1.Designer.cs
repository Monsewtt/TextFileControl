namespace TextFileControl
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnLoadFile = new Button();
            btnSaveFile = new Button();
            btnDeleteRow = new Button();
            btnAddRow = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(713, 412);
            dataGridView1.TabIndex = 0;
            // 
            // btnLoadFile
            // 
            btnLoadFile.Location = new Point(0, -1);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(713, 29);
            btnLoadFile.TabIndex = 1;
            btnLoadFile.Text = "Load File";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnSaveFile
            // 
            btnSaveFile.Location = new Point(747, 114);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(128, 50);
            btnSaveFile.TabIndex = 3;
            btnSaveFile.Text = "Save File";
            btnSaveFile.UseVisualStyleBackColor = true;
            btnSaveFile.Click += btnSaveFile_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.Location = new Point(747, 170);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(128, 50);
            btnDeleteRow.TabIndex = 4;
            btnDeleteRow.Text = "Delete Row";
            btnDeleteRow.UseVisualStyleBackColor = true;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(747, 226);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(128, 50);
            btnAddRow.TabIndex = 5;
            btnAddRow.Text = "Add Row";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 450);
            Controls.Add(btnAddRow);
            Controls.Add(btnDeleteRow);
            Controls.Add(btnSaveFile);
            Controls.Add(btnLoadFile);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
    private Button btnLoadFile;
        private Button btnSaveFile;
        private Button btnDeleteRow;
        private Button btnAddRow;
    }
}
