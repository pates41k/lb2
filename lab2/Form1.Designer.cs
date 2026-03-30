namespace lab2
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
            tbPoly2 = new TextBox();
            tbX = new TextBox();
            tbPoly1 = new TextBox();
            btnCreate = new Button();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnEvaluate = new Button();
            lblResult = new Label();
            lblCount = new Label();
            SuspendLayout();
            // 
            // tbPoly2
            // 
            tbPoly2.Location = new Point(326, 12);
            tbPoly2.Name = "tbPoly2";
            tbPoly2.Size = new Size(110, 25);
            tbPoly2.TabIndex = 0;
            // 
            // tbX
            // 
            tbX.Location = new Point(462, 12);
            tbX.Name = "tbX";
            tbX.Size = new Size(110, 25);
            tbX.TabIndex = 1;
            // 
            // tbPoly1
            // 
            tbPoly1.Location = new Point(200, 12);
            tbPoly1.Name = "tbPoly1";
            tbPoly1.Size = new Size(110, 25);
            tbPoly1.TabIndex = 2;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(211, 43);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(83, 25);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "button1";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(340, 43);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(83, 25);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "button2";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(474, 43);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(83, 25);
            btnSubtract.TabIndex = 5;
            btnSubtract.Text = "button3";
            btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(276, 74);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(83, 25);
            btnMultiply.TabIndex = 6;
            btnMultiply.Text = "button4";
            btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnEvaluate
            // 
            btnEvaluate.Location = new Point(413, 74);
            btnEvaluate.Name = "btnEvaluate";
            btnEvaluate.Size = new Size(83, 25);
            btnEvaluate.TabIndex = 7;
            btnEvaluate.Text = "button5";
            btnEvaluate.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(297, 102);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(43, 17);
            lblResult.TabIndex = 8;
            lblResult.Text = "label1";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(430, 102);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(43, 17);
            lblCount.TabIndex = 9;
            lblCount.Text = "label2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCount);
            Controls.Add(lblResult);
            Controls.Add(btnEvaluate);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(btnCreate);
            Controls.Add(tbPoly1);
            Controls.Add(tbX);
            Controls.Add(tbPoly2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbPoly2;
        private TextBox tbX;
        private TextBox tbPoly1;
        private Button btnCreate;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnEvaluate;
        private Label lblResult;
        private Label lblCount;
    }
}
