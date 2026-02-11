namespace домашна_работа__29._09._2023
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtNumberA = new System.Windows.Forms.TextBox();
            this.txtNumberB = new System.Windows.Forms.TextBox();
            this.txtNumberC = new System.Windows.Forms.TextBox();
            this.txtNumberD = new System.Windows.Forms.TextBox();
            this.txtResultUp = new System.Windows.Forms.TextBox();
            this.txtResultDown = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.lblEquels = new System.Windows.Forms.Label();
            this.btnCollection = new System.Windows.Forms.Button();
            this.btnDividing = new System.Windows.Forms.Button();
            this.btnSubtracting = new System.Windows.Forms.Button();
            this.btnMultiplication = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnThanks = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNumberA
            // 
            this.txtNumberA.Location = new System.Drawing.Point(94, 96);
            this.txtNumberA.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNumberA.Name = "txtNumberA";
            this.txtNumberA.Size = new System.Drawing.Size(78, 24);
            this.txtNumberA.TabIndex = 0;
            // 
            // txtNumberB
            // 
            this.txtNumberB.Location = new System.Drawing.Point(94, 114);
            this.txtNumberB.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNumberB.Name = "txtNumberB";
            this.txtNumberB.Size = new System.Drawing.Size(78, 24);
            this.txtNumberB.TabIndex = 1;
            // 
            // txtNumberC
            // 
            this.txtNumberC.Location = new System.Drawing.Point(234, 96);
            this.txtNumberC.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNumberC.Name = "txtNumberC";
            this.txtNumberC.Size = new System.Drawing.Size(78, 24);
            this.txtNumberC.TabIndex = 2;
            // 
            // txtNumberD
            // 
            this.txtNumberD.Location = new System.Drawing.Point(234, 114);
            this.txtNumberD.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNumberD.Name = "txtNumberD";
            this.txtNumberD.Size = new System.Drawing.Size(78, 24);
            this.txtNumberD.TabIndex = 3;
            // 
            // txtResultUp
            // 
            this.txtResultUp.Location = new System.Drawing.Point(374, 96);
            this.txtResultUp.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtResultUp.Name = "txtResultUp";
            this.txtResultUp.ReadOnly = true;
            this.txtResultUp.Size = new System.Drawing.Size(78, 24);
            this.txtResultUp.TabIndex = 4;
            // 
            // txtResultDown
            // 
            this.txtResultDown.Location = new System.Drawing.Point(374, 114);
            this.txtResultDown.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtResultDown.Name = "txtResultDown";
            this.txtResultDown.ReadOnly = true;
            this.txtResultDown.Size = new System.Drawing.Size(78, 24);
            this.txtResultDown.TabIndex = 5;
            // 
            // lblMethod
            // 
            this.lblMethod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMethod.Location = new System.Drawing.Point(182, 106);
            this.lblMethod.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(42, 22);
            this.lblMethod.TabIndex = 6;
            // 
            // lblEquels
            // 
            this.lblEquels.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEquels.Font = new System.Drawing.Font("Microsoft PhagsPa", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquels.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            this.lblEquels.Location = new System.Drawing.Point(322, 106);
            this.lblEquels.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblEquels.Name = "lblEquels";
            this.lblEquels.Size = new System.Drawing.Size(42, 22);
            this.lblEquels.TabIndex = 7;
            this.lblEquels.Text = "=";
            this.lblEquels.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCollection
            // 
            this.btnCollection.Location = new System.Drawing.Point(94, 206);
            this.btnCollection.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCollection.Name = "btnCollection";
            this.btnCollection.Size = new System.Drawing.Size(81, 32);
            this.btnCollection.TabIndex = 8;
            this.btnCollection.Text = "+";
            this.btnCollection.UseVisualStyleBackColor = true;
            this.btnCollection.Click += new System.EventHandler(this.btnCollection_Click);
            // 
            // btnDividing
            // 
            this.btnDividing.Location = new System.Drawing.Point(185, 206);
            this.btnDividing.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnDividing.Name = "btnDividing";
            this.btnDividing.Size = new System.Drawing.Size(81, 32);
            this.btnDividing.TabIndex = 9;
            this.btnDividing.Text = "/";
            this.btnDividing.UseVisualStyleBackColor = true;
            this.btnDividing.Click += new System.EventHandler(this.btnDividing_Click);
            // 
            // btnSubtracting
            // 
            this.btnSubtracting.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSubtracting.Location = new System.Drawing.Point(276, 206);
            this.btnSubtracting.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSubtracting.Name = "btnSubtracting";
            this.btnSubtracting.Size = new System.Drawing.Size(81, 32);
            this.btnSubtracting.TabIndex = 10;
            this.btnSubtracting.Text = "-";
            this.btnSubtracting.UseVisualStyleBackColor = true;
            this.btnSubtracting.Click += new System.EventHandler(this.btnSubtracting_Click);
            // 
            // btnMultiplication
            // 
            this.btnMultiplication.Font = new System.Drawing.Font("Microsoft PhagsPa", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMultiplication.Location = new System.Drawing.Point(367, 206);
            this.btnMultiplication.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnMultiplication.Name = "btnMultiplication";
            this.btnMultiplication.Size = new System.Drawing.Size(81, 32);
            this.btnMultiplication.TabIndex = 11;
            this.btnMultiplication.Text = "*";
            this.btnMultiplication.UseVisualStyleBackColor = true;
            this.btnMultiplication.Click += new System.EventHandler(this.btnMultiplication_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(198, 262);
            this.btnClear.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 32);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Clean";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(308, 262);
            this.btnExit.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(81, 32);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            this.label1.Location = new System.Drawing.Point(47, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(450, 33);
            this.label1.TabIndex = 14;
            this.label1.Text = "Welcome to the simple operations calculator";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnThanks
            // 
            this.btnThanks.Location = new System.Drawing.Point(425, 335);
            this.btnThanks.Name = "btnThanks";
            this.btnThanks.Size = new System.Drawing.Size(116, 30);
            this.btnThanks.TabIndex = 15;
            this.btnThanks.Text = "Press me :)";
            this.btnThanks.UseVisualStyleBackColor = true;
            this.btnThanks.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(543, 368);
            this.Controls.Add(this.btnThanks);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnMultiplication);
            this.Controls.Add(this.btnSubtracting);
            this.Controls.Add(this.btnDividing);
            this.Controls.Add(this.btnCollection);
            this.Controls.Add(this.lblEquels);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.txtResultDown);
            this.Controls.Add(this.txtResultUp);
            this.Controls.Add(this.txtNumberD);
            this.Controls.Add(this.txtNumberC);
            this.Controls.Add(this.txtNumberB);
            this.Controls.Add(this.txtNumberA);
            this.Controls.Add(this.btnClear);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Form1";
            this.Text = "Simple Calculater";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNumberA;
        private System.Windows.Forms.TextBox txtNumberB;
        private System.Windows.Forms.TextBox txtNumberC;
        private System.Windows.Forms.TextBox txtNumberD;
        private System.Windows.Forms.TextBox txtResultUp;
        private System.Windows.Forms.TextBox txtResultDown;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.Label lblEquels;
        private System.Windows.Forms.Button btnCollection;
        private System.Windows.Forms.Button btnDividing;
        private System.Windows.Forms.Button btnSubtracting;
        private System.Windows.Forms.Button btnMultiplication;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnThanks;
    }
}

