using QRCoder;
using System;
using System.Data.SQLite;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        SQLiteConnection conn;

        public MainWindow()
        {
            InitializeComponent();
            ConnectDatabase();
        }

        private void ConnectDatabase()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "billets.db");

            conn = new SQLiteConnection($"Data Source={dbPath};Version=3;");
            conn.Open();

            string query = @"CREATE TABLE IF NOT EXISTS Billets (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            NumTicket TEXT UNIQUE,
                            NomClient TEXT,
                            Numero TEXT,
                            Trajet TEXT,
                            Prix INTEGER
                            Utilise INTEGER DEFAULT 0
                        )";

            SQLiteCommand cmd = new SQLiteCommand(query, conn);
            cmd.ExecuteNonQuery();
        }

        private void CreerTicket_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string numTicket = "TCK" + DateTime.Now.ToString("yyyyMMdHHmmss");
                string Date = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                string nom = txtNom.Text;
                string numero = txtNumero.Text;
                string trajet = txtTrajet.Text;
                int prix = int.Parse(txtPrix.Text);

                pNom.Text =    nom;
                pNumero.Text =  numero;
                pTrajet.Text = trajet;
                pPrix.Text = prix + " FC";
                pNumTicket.Text = numTicket;
                pDate.Text =  Date;

                // 🔥 QR COMPLET
                string dataQR = numTicket + "|" + nom + "|" + numero + "|" + trajet + "|" + prix + "|" + Date;

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(dataQR, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                System.Drawing.Bitmap qrImage = qrCode.GetGraphic(20);

                BitmapImage bitmapImage;

                using (MemoryStream ms = new MemoryStream())
                {
                    qrImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Position = 0;

                    bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = ms;
                    bitmapImage.EndInit();
                    bitmapImage.Freeze();

                    imgQR.Source = bitmapImage;
                }

                // afficher QR
              

                // enregistrer en base
                string query = @"INSERT INTO Billets 
                                (NumTicket, NomClient, Numero, Trajet, Prix) 
                                VALUES (@num, @nom, @numero, @trajet, @prix)";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@num", numTicket);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@numero", numero);
                cmd.Parameters.AddWithValue("@trajet", trajet);
                cmd.Parameters.AddWithValue("@prix", prix);

                cmd.ExecuteNonQuery();

                // 🔥 impression directe
                ImprimerTicket(nom, numero, trajet, prix, bitmapImage);

                MessageBox.Show("Ticket créé et imprimé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void ImprimerTicket(string nom, string numero, string trajet, int prix, BitmapImage qrImage)
        {
            PrintDialog printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                StackPanel panel = new StackPanel
                {
                    Margin = new Thickness(20)
                };

                panel.Children.Add(new TextBlock { Text = "TRANSPORT KAKUMBI", FontSize = 18, FontWeight = FontWeights.Bold });
                panel.Children.Add(new TextBlock { Text = "----------------------------" });

                panel.Children.Add(new TextBlock { Text = "Client : " + nom });


                panel.Children.Add(new TextBlock { Text = "TEL : " + numero });


                panel.Children.Add(new TextBlock { Text = "Trajet : " + trajet });


                panel.Children.Add(new TextBlock { Text = "Prix : " + prix + " FC" });

               



                panel.Children.Add(new TextBlock { Text = "----------------------------" });

                System.Windows.Controls.Image qr = new System.Windows.Controls.Image
                {
                    Source = qrImage,
                    Width = 120,
                    Height = 120,
                    Margin = new Thickness(10)
                };

                panel.Children.Add(qr);

                printDialog.PrintVisual(panel, "Ticket");
            }
        }

        private void OpenScanner_Click(object sender, RoutedEventArgs e)
        {
            ScannerWindow scanner = new ScannerWindow();
            scanner.Show();
        }
        private void Imprimer_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog pd = new PrintDialog();

            if (pd.ShowDialog() == true)
            {
                pd.PrintVisual(ticketPreview, "Ticket");
            }
        }

        private void txtTrajet_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}