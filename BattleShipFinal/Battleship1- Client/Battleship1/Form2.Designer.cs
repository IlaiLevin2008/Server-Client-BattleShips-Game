namespace Battleship1
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.Add = new System.Windows.Forms.Button();
            this.Username = new System.Windows.Forms.TextBox();
            this.Password = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.Username2 = new System.Windows.Forms.Label();
            this.password2 = new System.Windows.Forms.Label();
            this.username3 = new System.Windows.Forms.Label();
            this.Wins = new System.Windows.Forms.Label();
            this.Loses = new System.Windows.Forms.Label();
            this.Login = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.searchPassword = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Firstname = new System.Windows.Forms.TextBox();
            this.Lastname = new System.Windows.Forms.TextBox();
            this.email = new System.Windows.Forms.TextBox();
            this.City = new System.Windows.Forms.ComboBox();
            this.rules = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Add
            // 
            this.Add.Location = new System.Drawing.Point(557, 357);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(94, 36);
            this.Add.TabIndex = 0;
            this.Add.Text = "Add User";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.AddUser);
            // 
            // Username
            // 
            this.Username.Location = new System.Drawing.Point(524, 23);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(190, 26);
            this.Username.TabIndex = 1;
            // 
            // Password
            // 
            this.Password.Location = new System.Drawing.Point(524, 75);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(190, 26);
            this.Password.TabIndex = 2;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(135, 23);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(190, 26);
            this.textBox3.TabIndex = 3;
            // 
            // Username2
            // 
            this.Username2.AutoSize = true;
            this.Username2.Location = new System.Drawing.Point(425, 23);
            this.Username2.Name = "Username2";
            this.Username2.Size = new System.Drawing.Size(93, 20);
            this.Username2.TabIndex = 4;
            this.Username2.Text = "User Name:";
            // 
            // password2
            // 
            this.password2.AutoSize = true;
            this.password2.Location = new System.Drawing.Point(425, 75);
            this.password2.Name = "password2";
            this.password2.Size = new System.Drawing.Size(82, 20);
            this.password2.TabIndex = 5;
            this.password2.Text = "Password:";
            // 
            // username3
            // 
            this.username3.AutoSize = true;
            this.username3.Location = new System.Drawing.Point(36, 23);
            this.username3.Name = "username3";
            this.username3.Size = new System.Drawing.Size(93, 20);
            this.username3.TabIndex = 6;
            this.username3.Text = "User Name:";
            // 
            // Wins
            // 
            this.Wins.AutoSize = true;
            this.Wins.Location = new System.Drawing.Point(471, 258);
            this.Wins.Name = "Wins";
            this.Wins.Size = new System.Drawing.Size(0, 20);
            this.Wins.TabIndex = 7;
            // 
            // Loses
            // 
            this.Loses.AutoSize = true;
            this.Loses.Location = new System.Drawing.Point(471, 300);
            this.Loses.Name = "Loses";
            this.Loses.Size = new System.Drawing.Size(0, 20);
            this.Loses.TabIndex = 8;
            // 
            // Login
            // 
            this.Login.Location = new System.Drawing.Point(184, 123);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(94, 36);
            this.Login.TabIndex = 9;
            this.Login.Text = "Login";
            this.Login.UseVisualStyleBackColor = true;
            this.Login.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "Password:";
            // 
            // searchPassword
            // 
            this.searchPassword.Location = new System.Drawing.Point(135, 75);
            this.searchPassword.Name = "searchPassword";
            this.searchPassword.Size = new System.Drawing.Size(190, 26);
            this.searchPassword.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(425, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "First Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(425, 172);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Last Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(425, 227);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "Email:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(425, 278);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "City:";
            // 
            // Firstname
            // 
            this.Firstname.Location = new System.Drawing.Point(524, 123);
            this.Firstname.Name = "Firstname";
            this.Firstname.Size = new System.Drawing.Size(190, 26);
            this.Firstname.TabIndex = 16;
            // 
            // Lastname
            // 
            this.Lastname.Location = new System.Drawing.Point(524, 172);
            this.Lastname.Name = "Lastname";
            this.Lastname.Size = new System.Drawing.Size(190, 26);
            this.Lastname.TabIndex = 17;
            // 
            // email
            // 
            this.email.Location = new System.Drawing.Point(524, 227);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(190, 26);
            this.email.TabIndex = 18;
            // 
            // City
            // 
            this.City.FormattingEnabled = true;
            this.City.Items.AddRange(new object[] {
            "Tel Aviv",
            "Givatayim",
            "Ramat Gan",
            "Holon",
            "Jerusalem",
            "Petah Tikva"});
            this.City.Location = new System.Drawing.Point(524, 278);
            this.City.Name = "City";
            this.City.Size = new System.Drawing.Size(190, 28);
            this.City.TabIndex = 19;
            // 
            // rules
            // 
            this.rules.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.rules.Location = new System.Drawing.Point(12, 205);
            this.rules.Name = "rules";
            this.rules.Size = new System.Drawing.Size(400, 274);
            this.rules.TabIndex = 20;
            this.rules.Text = resources.GetString("rules.Text");
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 544);
            this.Controls.Add(this.rules);
            this.Controls.Add(this.City);
            this.Controls.Add(this.email);
            this.Controls.Add(this.Lastname);
            this.Controls.Add(this.Firstname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.searchPassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.Loses);
            this.Controls.Add(this.Wins);
            this.Controls.Add(this.username3);
            this.Controls.Add(this.password2);
            this.Controls.Add(this.Username2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Username);
            this.Controls.Add(this.Add);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.TextBox Username;
        private System.Windows.Forms.TextBox Password;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label Username2;
        private System.Windows.Forms.Label password2;
        private System.Windows.Forms.Label username3;
        private System.Windows.Forms.Label Wins;
        private System.Windows.Forms.Label Loses;
        private System.Windows.Forms.Button Login;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox searchPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Firstname;
        private System.Windows.Forms.TextBox Lastname;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.ComboBox City;
        private System.Windows.Forms.Label rules;
    }
}