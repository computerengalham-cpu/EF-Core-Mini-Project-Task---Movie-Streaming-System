
using Movie_Streaming_System;

namespace cinma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using var db = new ApplicationDbContext();

            // 1. إضافة بيانات تجريبية لو قاعدة البيانات فارغة تماماً
            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Action" },
                    new Category { Name = "Drama" },
                    new Category { Name = "Sci-Fi" }
                );
                var user = new User();
                db.Users.Add(user);
                db.SaveChanges();
            }

            // 2. تعبئة قائمة التصنيفات
            cmbCategories.DataSource = db.Categories.ToList();
            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";

            // 3. تعبئة قائمة المستخدمين
            cmbUsers.DataSource = db.Users.ToList();
            cmbUsers.DisplayMember = "Name";
            cmbUsers.ValueMember = "Id";

            // 4. تحديث جدول الأفلام وقائمة الأفلام المتاحة
            RefreshMoviesGrid();
        }
        private void RefreshMoviesGrid()
        {
            using var db = new ApplicationDbContext();

            // جلب الأفلام وعرضها في الـ DataGridView
            var moviesList = db.Movies
                .Select(m => new { m.Id, m.Title, m.ReleaseYear, Category = m.Category.Name })
                .ToList();

            dgvMovies.DataSource = moviesList;

            // تحديث قائمة الأفلام المتاحة في الـ ComboBox الخاص بقسم التقييمات
            cmbMovies.DataSource = db.Movies.ToList();
            cmbMovies.DisplayMember = "Title";
            cmbMovies.ValueMember = "Id";
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMovieTitle.Text))
            {
                MessageBox.Show("Movie title is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new ApplicationDbContext();

            var newMovie = new Movie
            {
                Title = txtMovieTitle.Text,
                Description = txtMovieDesc.Text,
                ReleaseYear = int.TryParse(txtReleaseYear.Text, out int year) ? year : 2026,
                CategoryId = (int)cmbCategories.SelectedValue
            };

            db.Movies.Add(newMovie);
            db.SaveChanges();

            MessageBox.Show("✅ Movie Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // تنظيف الخانات وتحديث الشاشة
            txtMovieTitle.Clear();
            txtMovieDesc.Clear();
            txtReleaseYear.Clear();
            RefreshMoviesGrid();
        }

        private void btnAddToWatchlist_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedValue == null || cmbMovies.SelectedValue == null) return;

            int userId = (int)cmbUsers.SelectedValue;
            int movieId = (int)cmbMovies.SelectedValue;

            using var db = new ApplicationDbContext();

            // [Bonus Feature] التحقق ومنع التكرار في قائمة المشاهدة
            bool isAlreadyAdded = db.Watchlists.Any(w => w.UserId == userId && w.MovieId == movieId);

            if (isAlreadyAdded)
            {
                MessageBox.Show("⚠️ This movie is already in your watchlist!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var watchlistItem = new Watchlist { UserId = userId, MovieId = movieId };
                db.Watchlists.Add(watchlistItem);
                db.SaveChanges();
                MessageBox.Show("✅ Added to Watchlist!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddReview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Review comment cannot be empty!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // [Validation] فحص رقم التقييم
            if (numRating.Value < 1 || numRating.Value > 5)
            {
                MessageBox.Show("Rating must be between 1 and 5!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new ApplicationDbContext();

            var newReview = new Review
            {
                UserId = (int)cmbUsers.SelectedValue,
                MovieId = (int)cmbMovies.SelectedValue,
                Comment = txtComment.Text,
                Rating = (int)numRating.Value
            };

            db.Reviews.Add(newReview);
            db.SaveChanges();

            MessageBox.Show("Review Submitted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtComment.Clear();
            numRating.Value = 1;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshMoviesGrid();
        }
    }
}
