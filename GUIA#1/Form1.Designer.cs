namespace GUIA_1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn1 = new Button();
            lblPromedio = new Label();
            lblEstado = new Label();
            txt1 = new TextBox();
            txt3 = new TextBox();
            txt2 = new TextBox();
            btn2 = new Button();
            lbl3 = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            btn1.Location = new Point(206, 249);
            btn1.Name = "btn1";
            btn1.Size = new Size(150, 70);
            btn1.TabIndex = 0;
            btn1.Text = "Calcular";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // lblPromedio
            // 
            lblPromedio.AutoSize = true;
            lblPromedio.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            lblPromedio.Location = new Point(269, 355);
            lblPromedio.Name = "lblPromedio";
            lblPromedio.Size = new Size(0, 23);
            lblPromedio.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            lblEstado.Location = new Point(269, 412);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 23);
            lblEstado.TabIndex = 2;
            // 
            // txt1
            // 
            txt1.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            txt1.Location = new Point(269, 49);
            txt1.Name = "txt1";
            txt1.Size = new Size(270, 30);
            txt1.TabIndex = 3;
            // 
            // txt3
            // 
            txt3.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            txt3.Location = new Point(269, 191);
            txt3.Name = "txt3";
            txt3.Size = new Size(270, 30);
            txt3.TabIndex = 4;
            // 
            // txt2
            // 
            txt2.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            txt2.Location = new Point(269, 113);
            txt2.Name = "txt2";
            txt2.Size = new Size(270, 30);
            txt2.TabIndex = 5;
            // 
            // btn2
            // 
            btn2.Font = new Font("Cooper Black", 12F, FontStyle.Italic);
            btn2.Location = new Point(433, 249);
            btn2.Name = "btn2";
            btn2.Size = new Size(150, 70);
            btn2.TabIndex = 6;
            btn2.Text = "Limpiar";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Font = new Font("Cooper Black", 13.8F, FontStyle.Italic);
            lbl3.Location = new Point(126, 53);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(125, 26);
            lbl3.TabIndex = 7;
            lbl3.Text = "Parciar 1:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cooper Black", 13.8F, FontStyle.Italic);
            label1.Location = new Point(126, 195);
            label1.Name = "label1";
            label1.Size = new Size(125, 26);
            label1.TabIndex = 8;
            label1.Text = "Parciar 3:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cooper Black", 13.8F, FontStyle.Italic);
            label2.Location = new Point(126, 117);
            label2.Name = "label2";
            label2.Size = new Size(125, 26);
            label2.TabIndex = 9;
            label2.Text = "Parciar 2:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbl3);
            Controls.Add(btn2);
            Controls.Add(txt2);
            Controls.Add(txt3);
            Controls.Add(txt1);
            Controls.Add(lblEstado);
            Controls.Add(lblPromedio);
            Controls.Add(btn1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private Label lblPromedio;
        private Label lblEstado;
        private TextBox txt1;
        private TextBox txt3;
        private TextBox txt2;
        private Button btn2;
        private Label lbl3;
        private Label label1;
        private Label label2;
    }
}
