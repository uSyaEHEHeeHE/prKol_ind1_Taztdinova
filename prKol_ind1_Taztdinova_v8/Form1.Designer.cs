namespace prKol_ind1_Taztdinova_v8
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
            listBoxResult = new ListBox();
            buttonLoad = new Button();
            labelInfo = new Label();
            SuspendLayout();
            // 
            // listBoxResult
            // 
            listBoxResult.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            listBoxResult.FormattingEnabled = true;
            listBoxResult.ItemHeight = 21;
            listBoxResult.Location = new Point(146, 19);
            listBoxResult.Name = "listBoxResult";
            listBoxResult.Size = new Size(482, 340);
            listBoxResult.TabIndex = 0;
            // 
            // buttonLoad
            // 
            buttonLoad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLoad.Location = new Point(243, 386);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(270, 31);
            buttonLoad.TabIndex = 1;
            buttonLoad.Text = "Загрузить";
            buttonLoad.UseVisualStyleBackColor = true;
            buttonLoad.Click += buttonLoad_Click;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labelInfo.Location = new Point(276, 362);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(207, 21);
            labelInfo.TabIndex = 2;
            labelInfo.Text = "Нажмите чтобы загрузить";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelInfo);
            Controls.Add(buttonLoad);
            Controls.Add(listBoxResult);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxResult;
        private Button buttonLoad;
        private Label labelInfo;
    }
}