namespace GestorDeRestaurantePII2025
{
    partial class GestorRestaurante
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
            menuRestaurante = new MenuStrip();
            testToolStripMenuItem = new ToolStripMenuItem();
            categoriasDeComidaToolStripMenuItem = new ToolStripMenuItem();
            platillosToolStripMenuItem = new ToolStripMenuItem();
            holaToolStripMenuItem = new ToolStripMenuItem();
            ordenesToolStripMenuItem = new ToolStripMenuItem();
            menuRestaurante.SuspendLayout();
            SuspendLayout();
            // 
            // menuRestaurante
            // 
            menuRestaurante.Items.AddRange(new ToolStripItem[] { testToolStripMenuItem, holaToolStripMenuItem });
            menuRestaurante.Location = new Point(0, 0);
            menuRestaurante.Name = "menuRestaurante";
            menuRestaurante.Size = new Size(800, 24);
            menuRestaurante.TabIndex = 0;
            menuRestaurante.Text = "Gestor de Restaurante";
            // 
            // testToolStripMenuItem
            // 
            testToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoriasDeComidaToolStripMenuItem, platillosToolStripMenuItem });
            testToolStripMenuItem.Name = "testToolStripMenuItem";
            testToolStripMenuItem.Size = new Size(106, 20);
            testToolStripMenuItem.Text = "Mantenimientos";
            // 
            // categoriasDeComidaToolStripMenuItem
            // 
            categoriasDeComidaToolStripMenuItem.Name = "categoriasDeComidaToolStripMenuItem";
            categoriasDeComidaToolStripMenuItem.Size = new Size(189, 22);
            categoriasDeComidaToolStripMenuItem.Text = "Categorias de comida";
            // 
            // platillosToolStripMenuItem
            // 
            platillosToolStripMenuItem.Name = "platillosToolStripMenuItem";
            platillosToolStripMenuItem.Size = new Size(189, 22);
            platillosToolStripMenuItem.Text = "Platillos";
            // 
            // holaToolStripMenuItem
            // 
            holaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ordenesToolStripMenuItem });
            holaToolStripMenuItem.Name = "holaToolStripMenuItem";
            holaToolStripMenuItem.Size = new Size(70, 20);
            holaToolStripMenuItem.Text = "Gestiones";
            // 
            // ordenesToolStripMenuItem
            // 
            ordenesToolStripMenuItem.Name = "ordenesToolStripMenuItem";
            ordenesToolStripMenuItem.Size = new Size(180, 22);
            ordenesToolStripMenuItem.Text = "Ordenes";
            // 
            // GestorRestaurante
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuRestaurante);
            MainMenuStrip = menuRestaurante;
            Name = "GestorRestaurante";
            Text = "Form1";
            menuRestaurante.ResumeLayout(false);
            menuRestaurante.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuRestaurante;
        private ToolStripMenuItem testToolStripMenuItem;
        private ToolStripMenuItem holaToolStripMenuItem;
        private ToolStripMenuItem categoriasDeComidaToolStripMenuItem;
        private ToolStripMenuItem platillosToolStripMenuItem;
        private ToolStripMenuItem ordenesToolStripMenuItem;
    }
}
