namespace FilesPressure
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
            panel1 = new Panel();
            Target = new RichTextBox();
            start = new Button();
            Fileset = new Button();
            button2 = new Button();
            FileTarget = new TextBox();
            Delete = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AllowDrop = true;
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Location = new Point(70, 58);
            panel1.Name = "panel1";
            panel1.Size = new Size(1008, 333);
            panel1.TabIndex = 0;
            panel1.DragDrop += panel1_DragDrop;
            panel1.DragEnter += panel1_DragEnter;
            panel1.Paint += panel1_Paint;
            // 
            // Target
            // 
            Target.Location = new Point(70, 417);
            Target.Name = "Target";
            Target.Size = new Size(1008, 175);
            Target.TabIndex = 0;
            Target.Text = "";
            Target.TextChanged += Target_TextChanged;
            // 
            // start
            // 
            start.Location = new Point(822, 616);
            start.Name = "start";
            start.Size = new Size(256, 133);
            start.TabIndex = 1;
            start.Text = "Convert";
            start.UseVisualStyleBackColor = true;
            start.Click += start_Click;
            // 
            // Fileset
            // 
            Fileset.Location = new Point(70, 619);
            Fileset.Name = "Fileset";
            Fileset.Size = new Size(46, 34);
            Fileset.TabIndex = 4;
            Fileset.Text = "...";
            Fileset.UseVisualStyleBackColor = true;
            Fileset.Click += Fileset_Click;
            // 
            // button2
            // 
            button2.Location = new Point(536, 729);
            button2.Name = "button2";
            button2.Size = new Size(9, 8);
            button2.TabIndex = 5;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // FileTarget
            // 
            FileTarget.Location = new Point(122, 622);
            FileTarget.Name = "FileTarget";
            FileTarget.Size = new Size(675, 31);
            FileTarget.TabIndex = 6;
            FileTarget.TextChanged += FileTarget_TextChanged;
            // 
            // Delete
            // 
            Delete.Location = new Point(671, 659);
            Delete.Name = "Delete";
            Delete.Size = new Size(126, 90);
            Delete.TabIndex = 7;
            Delete.Text = "削除";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 771);
            Controls.Add(Delete);
            Controls.Add(FileTarget);
            Controls.Add(button2);
            Controls.Add(Fileset);
            Controls.Add(Target);
            Controls.Add(start);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button start;
        private RichTextBox Target;
        private Button Fileset;
        private Button button2;
        private TextBox FileTarget;
        private Button Delete;
    }
}
