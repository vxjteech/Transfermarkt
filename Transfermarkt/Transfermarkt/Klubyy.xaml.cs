using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Transfermarkt
{
    public partial class Klubyy : Window
    {
        string connectionString = "server=localhost;port=3307;database=transfermarkt;user=root;password=;";

        public Klubyy()
        {
            InitializeComponent();
            LoadTeams();
        }

        private void LoadTeams()
        {
            PlayersPanel.Children.Clear();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    name,
                    country,
                    league,
                    logo
                FROM teams
                ORDER BY name ASC
            ";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string clubName = reader["name"]?.ToString();
                            string country = reader["country"]?.ToString();
                            string league = reader["league"]?.ToString();
                            string logoPath = reader["logo"]?.ToString();

                            Grid grid = new Grid
                            {
                                Margin = new Thickness(0, 10, 0, 0)
                            };

                            Border border = new Border
                            {
                                Width = 800,
                                Height = 40,
                                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223651")),
                                CornerRadius = new CornerRadius(12),
                                Margin = new Thickness(5)
                            };

                            grid.Children.Add(border);

                            // CLUB NAME
                            grid.Children.Add(new Label
                            {
                                Content = clubName,
                                FontSize = 16,
                                FontWeight = FontWeights.Bold,
                                Margin = new Thickness(68, 0, 0, 0),
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left
                            });

                            // COUNTRY
                            grid.Children.Add(new Label
                            {
                                Content = country,
                                FontSize = 16,
                                Margin = new Thickness(320, 0, 0, 0),
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left
                            });

                            // LEAGUE
                            grid.Children.Add(new Label
                            {
                                Content = league,
                                FontSize = 16,
                                Margin = new Thickness(500, 0, 0, 0),
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left
                            });

                            // ===== LOGO FIX =====
                            Image teamLogo = new Image
                            {
                                Height = 25,
                                Width = 25,
                                Margin = new Thickness(700, 0, 0, 0),
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Stretch = Stretch.Uniform
                            };

                            BitmapImage LoadImage(string path)
                            {
                                if (string.IsNullOrWhiteSpace(path))
                                    return null;

                                try
                                {
                                    BitmapImage bmp = new BitmapImage();
                                    bmp.BeginInit();
                                    bmp.CacheOption = BitmapCacheOption.OnLoad;

                                    // URL IMAGE FIX (důležitý blok)
                                    if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                                    {
                                        // důležité: donutit download přes stream
                                        using (var webClient = new System.Net.WebClient())
                                        {
                                            webClient.Headers.Add("User-Agent", "Mozilla/5.0");

                                            byte[] data = webClient.DownloadData(path);

                                            using (var stream = new System.IO.MemoryStream(data))
                                            {
                                                bmp.StreamSource = stream;
                                                bmp.EndInit();
                                                bmp.Freeze();
                                                return bmp;
                                            }
                                        }
                                    }

                                    // pack resource
                                    if (path.StartsWith("pack:", StringComparison.OrdinalIgnoreCase))
                                    {
                                        bmp.UriSource = new Uri(path, UriKind.Absolute);
                                    }
                                    // lokální soubor
                                    else if (System.IO.File.Exists(path))
                                    {
                                        bmp.UriSource = new Uri(path, UriKind.Absolute);
                                    }
                                    // relativní pack fallback
                                    else
                                    {
                                        bmp.UriSource = new Uri($"pack://application:,,,/{path}", UriKind.Absolute);
                                    }

                                    bmp.EndInit();
                                    bmp.Freeze();
                                    return bmp;
                                }
                                catch
                                {
                                    return null;
                                }
                            }

                            var logo = LoadImage(logoPath);

                            if (logo != null)
                            {
                                teamLogo.Source = logo;
                            }
                            else
                            {
                                try
                                {
                                    teamLogo.Source = new BitmapImage(
                                        new Uri("pack://application:,,,/Images/default.png", UriKind.Absolute)
                                    );
                                }
                                catch { }
                            }

                            grid.Children.Add(teamLogo);

                            PlayersPanel.Children.Add(grid);
                        }
                    }

                    connection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainWindow okno = new MainWindow();
            okno.Show();
            Close();
        }

        private void Týmy_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Hráči_Click(object sender, RoutedEventArgs e)
        {
            Hraci okno = new Hraci();
            okno.Show();
            this.Close();
        }

        private void Prestupy_Click(object sender, RoutedEventArgs e)
        {
            Prestupy okno = new Prestupy();
            okno.Show();
            this.Close();
        }

        private void PridatKlub(object sender, RoutedEventArgs e)
        {
            Window dialog = new Window
            {
                Title = "Přidat klub",
                Width = 850,
                Height = 500,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#09172B"))
            };

            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(20)
            };

            TextBox txtName = new TextBox();
            TextBox txtLeague = new TextBox();
            TextBox txtCountry = new TextBox();
            TextBox txtLogo = new TextBox();

            panel.Children.Add(new Label { Content = "Jméno" });
            panel.Children.Add(txtName);

            panel.Children.Add(new Label { Content = "Liga" });
            panel.Children.Add(txtLeague);

            panel.Children.Add(new Label { Content = "Země" });
            panel.Children.Add(txtCountry);

            panel.Children.Add(new Label { Content = "Logo (URL)" });
            panel.Children.Add(txtLogo);

            Button btnSave = new Button
            {
                Content = "Přidat klub",
                Width = 200,
                Height = 40,
                Margin = new Thickness(20, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            panel.Children.Add(btnSave);

            dialog.Content = panel;

            btnSave.Click += (s, args) =>
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        string insert = @"
                    INSERT INTO teams
                    (
                        name,
                        league,
                        country,
                        logo
                    )
                    VALUES
                    (
                        @name,
                        @league,
                        @country,
                        @logo
                    )";

                        MySqlCommand cmd = new MySqlCommand(insert, connection);

                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@league", txtLeague.Text);
                        cmd.Parameters.AddWithValue("@country", txtCountry.Text);
                        cmd.Parameters.AddWithValue("@logo", txtLogo.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Klub přidán.");

                    PlayersPanel.Children.Clear();
                    LoadTeams();

                    dialog.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            dialog.ShowDialog();
        }
    }
}