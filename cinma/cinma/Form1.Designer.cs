namespace cinma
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAddMovie = new Button();
            cmbCategories = new ComboBox();
            txtReleaseYear = new TextBox();
            txtMovieDesc = new TextBox();
            txtMovieTitle = new TextBox();
            groupBox2 = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            btnAddReview = new Button();
            txtComment = new TextBox();
            numRating = new NumericUpDown();
            btnAddToWatchlist = new Button();
            cmbMovies = new ComboBox();
            cmbUsers = new ComboBox();
            groupBox3 = new GroupBox();
            btnRefresh = new Button();
            dgvMovies = new DataGridView();
            label9 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRating).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovies).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnAddMovie);
            groupBox1.Controls.Add(cmbCategories);
            groupBox1.Controls.Add(txtReleaseYear);
            groupBox1.Controls.Add(txtMovieDesc);
            groupBox1.Controls.Add(txtMovieTitle);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(39, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(296, 180);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add Movie";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 122);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 8;
            label4.Text = "Category :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 88);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 7;
            label3.Text = "Release Year :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 59);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 6;
            label2.Text = "Description :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 26);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 5;
            label1.Text = "Movie Title :";
            // 
            // btnAddMovie
            // 
            btnAddMovie.BackColor = Color.FromArgb(230, 164, 164);
            btnAddMovie.FlatStyle = FlatStyle.Flat;
            btnAddMovie.ForeColor = Color.White;
            btnAddMovie.Location = new Point(91, 151);
            btnAddMovie.Name = "btnAddMovie";
            btnAddMovie.Size = new Size(75, 23);
            btnAddMovie.TabIndex = 4;
            btnAddMovie.Text = "Add Movie";
            btnAddMovie.UseVisualStyleBackColor = false;
            btnAddMovie.Click += btnAddMovie_Click;
            // 
            // cmbCategories
            // 
            cmbCategories.FormattingEnabled = true;
            cmbCategories.Location = new Point(91, 114);
            cmbCategories.Name = "cmbCategories";
            cmbCategories.Size = new Size(121, 23);
            cmbCategories.TabIndex = 3;
            // 
            // txtReleaseYear
            // 
            txtReleaseYear.Location = new Point(91, 85);
            txtReleaseYear.Name = "txtReleaseYear";
            txtReleaseYear.Size = new Size(100, 23);
            txtReleaseYear.TabIndex = 2;
            // 
            // txtMovieDesc
            // 
            txtMovieDesc.Location = new Point(91, 51);
            txtMovieDesc.Name = "txtMovieDesc";
            txtMovieDesc.Size = new Size(100, 23);
            txtMovieDesc.TabIndex = 1;
            // 
            // txtMovieTitle
            // 
            txtMovieTitle.Location = new Point(91, 22);
            txtMovieTitle.Name = "txtMovieTitle";
            txtMovieTitle.Size = new Size(100, 23);
            txtMovieTitle.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(btnAddReview);
            groupBox2.Controls.Add(txtComment);
            groupBox2.Controls.Add(numRating);
            groupBox2.Controls.Add(btnAddToWatchlist);
            groupBox2.Controls.Add(cmbMovies);
            groupBox2.Controls.Add(cmbUsers);
            groupBox2.Location = new Point(39, 269);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(296, 240);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Actions";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 162);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 12;
            label8.Text = "Rating (1-5) :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 136);
            label7.Name = "label7";
            label7.Size = new Size(67, 15);
            label7.TabIndex = 11;
            label7.Text = "Comment :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 49);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 10;
            label6.Text = "Select Movie :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 23);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 9;
            label5.Text = "Select User :";
            // 
            // btnAddReview
            // 
            btnAddReview.BackColor = Color.FromArgb(230, 164, 164);
            btnAddReview.FlatStyle = FlatStyle.Flat;
            btnAddReview.ForeColor = SystemColors.Window;
            btnAddReview.Location = new Point(72, 211);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(121, 23);
            btnAddReview.TabIndex = 5;
            btnAddReview.Text = "Submit Review";
            btnAddReview.UseVisualStyleBackColor = false;
            btnAddReview.Click += btnAddReview_Click;
            // 
            // txtComment
            // 
            txtComment.Location = new Point(92, 128);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(100, 23);
            txtComment.TabIndex = 4;
            // 
            // numRating
            // 
            numRating.Location = new Point(92, 160);
            numRating.Name = "numRating";
            numRating.Size = new Size(120, 23);
            numRating.TabIndex = 3;
            // 
            // btnAddToWatchlist
            // 
            btnAddToWatchlist.BackColor = Color.FromArgb(230, 164, 164);
            btnAddToWatchlist.FlatStyle = FlatStyle.Flat;
            btnAddToWatchlist.ForeColor = Color.White;
            btnAddToWatchlist.Location = new Point(72, 89);
            btnAddToWatchlist.Name = "btnAddToWatchlist";
            btnAddToWatchlist.Size = new Size(145, 23);
            btnAddToWatchlist.TabIndex = 2;
            btnAddToWatchlist.Text = "Add to Watchlist";
            btnAddToWatchlist.UseVisualStyleBackColor = false;
            btnAddToWatchlist.Click += btnAddToWatchlist_Click;
            // 
            // cmbMovies
            // 
            cmbMovies.FormattingEnabled = true;
            cmbMovies.Location = new Point(91, 49);
            cmbMovies.Name = "cmbMovies";
            cmbMovies.Size = new Size(121, 23);
            cmbMovies.TabIndex = 1;
            // 
            // cmbUsers
            // 
            cmbUsers.FormattingEnabled = true;
            cmbUsers.Location = new Point(91, 20);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(121, 23);
            cmbUsers.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(btnRefresh);
            groupBox3.Controls.Add(dgvMovies);
            groupBox3.Location = new Point(403, 60);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(302, 180);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Display";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(230, 164, 164);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(104, 122);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvMovies
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 240, 240);
            dgvMovies.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMovies.BackgroundColor = Color.White;
            dgvMovies.BorderStyle = BorderStyle.None;
            dgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovies.Location = new Point(19, 29);
            dgvMovies.Name = "dgvMovies";
            dgvMovies.Size = new Size(240, 87);
            dgvMovies.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Cursor = Cursors.Cross;
            label9.FlatStyle = FlatStyle.Popup;
            label9.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(255, 128, 128);
            label9.Location = new Point(251, 9);
            label9.Name = "label9";
            label9.Size = new Size(176, 37);
            label9.TabIndex = 3;
            label9.Text = "Movie Magic";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 245);
            ClientSize = new Size(800, 601);
            Controls.Add(label9);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRating).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovies).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnAddMovie;
        private ComboBox cmbCategories;
        private TextBox txtReleaseYear;
        private TextBox txtMovieDesc;
        private TextBox txtMovieTitle;
        private GroupBox groupBox2;
        private Button btnAddReview;
        private TextBox txtComment;
        private NumericUpDown numRating;
        private Button btnAddToWatchlist;
        private ComboBox cmbMovies;
        private ComboBox cmbUsers;
        private GroupBox groupBox3;
        private Button btnRefresh;
        private DataGridView dgvMovies;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label9;
    }
}
