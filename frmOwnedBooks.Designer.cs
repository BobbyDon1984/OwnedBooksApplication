namespace OwnedBooks
{
    partial class frmOwnedBooks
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFilterType = new System.Windows.Forms.Label();
            this.cboFilterType = new System.Windows.Forms.ComboBox();
            this.lblFilterDetials = new System.Windows.Forms.Label();
            this.cboFilterDetails = new System.Windows.Forms.ComboBox();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblTotalBooks = new System.Windows.Forms.Label();
            this.ownedBooksDataSet = new OwnedBooks.OwnedBooksDataSet();
            this.ownedBooksDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.booksBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.booksTableAdapter = new OwnedBooks.OwnedBooksDataSetTableAdapters.BooksTableAdapter();
            this.tableAdapterManager = new OwnedBooks.OwnedBooksDataSetTableAdapters.TableAdapterManager();
            this.ColumnTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPublisher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnGenre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnMediaType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnSeries = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnBookInSeries = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ownedBooksDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ownedBooksDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.booksBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFilterType
            // 
            this.lblFilterType.AutoSize = true;
            this.lblFilterType.Location = new System.Drawing.Point(12, 9);
            this.lblFilterType.Name = "lblFilterType";
            this.lblFilterType.Size = new System.Drawing.Size(59, 13);
            this.lblFilterType.TabIndex = 0;
            this.lblFilterType.Text = "Filter Type:";
            // 
            // cboFilterType
            // 
            this.cboFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterType.FormattingEnabled = true;
            this.cboFilterType.Items.AddRange(new object[] {
            "Author",
            "Publisher",
            "Genre",
            "Series",
            "Media Type"});
            this.cboFilterType.Location = new System.Drawing.Point(77, 6);
            this.cboFilterType.Name = "cboFilterType";
            this.cboFilterType.Size = new System.Drawing.Size(121, 21);
            this.cboFilterType.TabIndex = 1;
            this.cboFilterType.Tag = "Filter Type";
            this.cboFilterType.SelectedIndexChanged += new System.EventHandler(this.cboFIlterType_SelectedIndexChanged);
            // 
            // lblFilterDetials
            // 
            this.lblFilterDetials.AutoSize = true;
            this.lblFilterDetials.Location = new System.Drawing.Point(204, 9);
            this.lblFilterDetials.Name = "lblFilterDetials";
            this.lblFilterDetials.Size = new System.Drawing.Size(67, 13);
            this.lblFilterDetials.TabIndex = 0;
            this.lblFilterDetials.Text = "Filter Details:";
            // 
            // cboFilterDetails
            // 
            this.cboFilterDetails.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDetails.FormattingEnabled = true;
            this.cboFilterDetails.Location = new System.Drawing.Point(277, 6);
            this.cboFilterDetails.Name = "cboFilterDetails";
            this.cboFilterDetails.Size = new System.Drawing.Size(121, 21);
            this.cboFilterDetails.TabIndex = 2;
            this.cboFilterDetails.Tag = "Filter Details";
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnTitle,
            this.ColumnAuthor,
            this.ColumnPublisher,
            this.ColumnGenre,
            this.ColumnMediaType,
            this.ColumnSeries,
            this.ColumnBookInSeries});
            this.dgvBooks.Location = new System.Drawing.Point(12, 43);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.Size = new System.Drawing.Size(1125, 428);
            this.dgvBooks.TabIndex = 0;
            this.dgvBooks.TabStop = false;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(405, 6);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(75, 23);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnViewAll
            // 
            this.btnViewAll.Location = new System.Drawing.Point(486, 6);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(75, 23);
            this.btnViewAll.TabIndex = 5;
            this.btnViewAll.Text = "View All";
            this.btnViewAll.UseVisualStyleBackColor = true;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.Location = new System.Drawing.Point(1062, 477);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Location = new System.Drawing.Point(12, 477);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.Location = new System.Drawing.Point(93, 477);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblTotalBooks
            // 
            this.lblTotalBooks.AutoSize = true;
            this.lblTotalBooks.Location = new System.Drawing.Point(567, 11);
            this.lblTotalBooks.Name = "lblTotalBooks";
            this.lblTotalBooks.Size = new System.Drawing.Size(40, 13);
            this.lblTotalBooks.TabIndex = 0;
            this.lblTotalBooks.Text = "Books:";
            // 
            // ownedBooksDataSet
            // 
            this.ownedBooksDataSet.DataSetName = "OwnedBooksDataSet";
            this.ownedBooksDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ownedBooksDataSetBindingSource
            // 
            this.ownedBooksDataSetBindingSource.DataSource = this.ownedBooksDataSet;
            this.ownedBooksDataSetBindingSource.Position = 0;
            // 
            // booksBindingSource
            // 
            this.booksBindingSource.DataMember = "Books";
            this.booksBindingSource.DataSource = this.ownedBooksDataSet;
            // 
            // booksTableAdapter
            // 
            this.booksTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AuthorsTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.BooksTableAdapter = this.booksTableAdapter;
            this.tableAdapterManager.GenresTableAdapter = null;
            this.tableAdapterManager.MediaTypesTableAdapter = null;
            this.tableAdapterManager.PublishersTableAdapter = null;
            this.tableAdapterManager.SeriesTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = OwnedBooks.OwnedBooksDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // ColumnTitle
            // 
            this.ColumnTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnTitle.HeaderText = "Title";
            this.ColumnTitle.Name = "ColumnTitle";
            this.ColumnTitle.ReadOnly = true;
            this.ColumnTitle.Width = 52;
            // 
            // ColumnAuthor
            // 
            this.ColumnAuthor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnAuthor.HeaderText = "Author";
            this.ColumnAuthor.Name = "ColumnAuthor";
            this.ColumnAuthor.ReadOnly = true;
            this.ColumnAuthor.Width = 63;
            // 
            // ColumnPublisher
            // 
            this.ColumnPublisher.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnPublisher.HeaderText = "Publisher";
            this.ColumnPublisher.Name = "ColumnPublisher";
            this.ColumnPublisher.ReadOnly = true;
            this.ColumnPublisher.Width = 75;
            // 
            // ColumnGenre
            // 
            this.ColumnGenre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnGenre.HeaderText = "Genre";
            this.ColumnGenre.Name = "ColumnGenre";
            this.ColumnGenre.ReadOnly = true;
            this.ColumnGenre.Width = 61;
            // 
            // ColumnMediaType
            // 
            this.ColumnMediaType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnMediaType.HeaderText = "Media Type";
            this.ColumnMediaType.Name = "ColumnMediaType";
            this.ColumnMediaType.ReadOnly = true;
            this.ColumnMediaType.Width = 88;
            // 
            // ColumnSeries
            // 
            this.ColumnSeries.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColumnSeries.HeaderText = "Series";
            this.ColumnSeries.Name = "ColumnSeries";
            this.ColumnSeries.ReadOnly = true;
            this.ColumnSeries.Width = 61;
            // 
            // ColumnBookInSeries
            // 
            this.ColumnBookInSeries.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            this.ColumnBookInSeries.DefaultCellStyle = dataGridViewCellStyle1;
            this.ColumnBookInSeries.HeaderText = "Series #";
            this.ColumnBookInSeries.Name = "ColumnBookInSeries";
            this.ColumnBookInSeries.ReadOnly = true;
            this.ColumnBookInSeries.Width = 71;
            // 
            // frmOwnedBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1149, 511);
            this.Controls.Add(this.lblTotalBooks);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnViewAll);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.cboFilterDetails);
            this.Controls.Add(this.lblFilterDetials);
            this.Controls.Add(this.cboFilterType);
            this.Controls.Add(this.lblFilterType);
            this.Name = "frmOwnedBooks";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Books Owned";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmOwnedBooks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ownedBooksDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ownedBooksDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.booksBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private OwnedBooksDataSet ownedBooksDataSet;
        private System.Windows.Forms.BindingSource ownedBooksDataSetBindingSource;
        private System.Windows.Forms.BindingSource booksBindingSource;
        private OwnedBooksDataSetTableAdapters.BooksTableAdapter booksTableAdapter;
        private OwnedBooksDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Label lblFilterType;
        private System.Windows.Forms.ComboBox cboFilterType;
        private System.Windows.Forms.Label lblFilterDetials;
        private System.Windows.Forms.ComboBox cboFilterDetails;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblTotalBooks;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAuthor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPublisher;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnGenre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnMediaType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnSeries;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnBookInSeries;
    }
}

