using System;
using System.Drawing;
using System.Windows.Forms;

namespace Club_Start.Forms
{
    partial class UpdateAttendance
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
            label1 = new Label();
            comboBox1 = new ComboBox();
            BtnChangeSport = new Button();
            BtnCancel = new Button();
            comboBox2 = new ComboBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 15);
            label1.Name = "label1";
            label1.Size = new Size(130, 15);
            label1.TabIndex = 0;
            label1.Text = "Выберите спорстмена";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(17, 33);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(253, 23);
            comboBox1.TabIndex = 1;
            // 
            // BtnChangeSport
            // 
            BtnChangeSport.Location = new Point(151, 290);
            BtnChangeSport.Name = "BtnChangeSport";
            BtnChangeSport.Size = new Size(173, 58);
            BtnChangeSport.TabIndex = 2;
            BtnChangeSport.Text = "Изменить";
            BtnChangeSport.UseVisualStyleBackColor = true;
            BtnChangeSport.Click += BtnChangeSport_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.Location = new Point(12, 290);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(118, 58);
            BtnCancel.TabIndex = 3;
            BtnCancel.Text = "Отмена";
            BtnCancel.UseVisualStyleBackColor = true;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(17, 88);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(253, 23);
            comboBox2.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 70);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 4;
            label2.Text = "Выберите тренера";
            // 
            // UpdateAttendance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 360);
            Controls.Add(comboBox2);
            Controls.Add(label2);
            Controls.Add(BtnCancel);
            Controls.Add(BtnChangeSport);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Name = "UpdateAttendance";
            Text = "Update";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button BtnChangeSport;
        private Button BtnCancel;
        private ComboBox comboBox2;
        private Label label2;
    }
}