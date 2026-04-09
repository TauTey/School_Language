using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Языковая_школа
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Client _currentClient = new Client();
        private bool _isEditMode = false;
        private string _selectedPhotoPath = null;

        public AddEditPage()
        {
            InitializeComponent();
            TBlockID.Visibility = Visibility.Collapsed;
            TBoxID.Visibility = Visibility.Collapsed;
        }

        public AddEditPage(Client selectedClient)
        {
            InitializeComponent();
            _currentClient = selectedClient;
            _isEditMode = true;
            TBlockID.Visibility = Visibility.Visible;
            TBoxID.Visibility = Visibility.Visible;
            TBoxID.IsReadOnly = true;
            LoadClientData();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BirthDate.DisplayDateEnd = DateTime.Today;
        }

        private void LoadClientData()
        {
            TBoxID.Text = _currentClient.ID.ToString();
            TBoxID.IsReadOnly = true;

            TBoxFirstName.Text = _currentClient.LastName;
            TBoxLastName.Text = _currentClient.FirstName;
            TBoxPathronic.Text = _currentClient.Patronymic;
            TBoxEmail.Text = _currentClient.Email;
            TBoxPhone.Text = _currentClient.Phone;
            BirthDate.SelectedDate = _currentClient.Birthday;

            if (_currentClient.GenderCode == "м")
                ComboGender.SelectedIndex = 0;
            else
                ComboGender.SelectedIndex = 1;

            if (!string.IsNullOrEmpty(_currentClient.PhotoPath))
            {
                try
                {
                    // Преобразуем относительный путь в полный
                    string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _currentClient.PhotoPath);

                    if (File.Exists(fullPath))
                    {
                        _selectedPhotoPath = fullPath;

                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(fullPath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        ClientImage.Source = bitmap;
                    }
                    else
                    {
                        // Файл не найден - показываем заглушку
                        ClientImage.Source = new BitmapImage(new Uri("/res/school_logo.png", UriKind.Relative));
                    }
                }
                catch (Exception ex)
                {
                    ClientImage.Source = new BitmapImage(new Uri("/res/school_logo.png", UriKind.Relative));
                }
            }
            else
            {
                // Нет фото - показываем заглушку
                ClientImage.Source = new BitmapImage(new Uri("/res/school_logo.png", UriKind.Relative));
            }
        }

        private void LoadImage(string path)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(path);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                ClientImage.Source = bitmap;
            }
            catch
            {
                // Если не загрузилось - показываем заглушку
                ClientImage.Source = new BitmapImage(new Uri("/res/school_logo.png", UriKind.Relative));
            }
        }

        private bool ValidateFields()
        {
            // Проверка ФИО (только буквы, пробел, дефис)
            Regex nameRegex = new Regex(@"^[a-zA-Zа-яА-ЯёЁ\s\-]+$");

            if (string.IsNullOrWhiteSpace(TBoxFirstName.Text) || !nameRegex.IsMatch(TBoxFirstName.Text))
            {
                MessageBox.Show("Фамилия должна содержать только буквы, пробелы и дефисы");
                return false;
            }
            if (TBoxFirstName.Text.Length > 50)
            {
                MessageBox.Show("Фамилия не может быть длиннее 50 символов");
                return false;
            }

            if (string.IsNullOrWhiteSpace(TBoxLastName.Text) || !nameRegex.IsMatch(TBoxLastName.Text))
            {
                MessageBox.Show("Имя должно содержать только буквы, пробелы и дефисы");
                return false;
            }
            if (TBoxLastName.Text.Length > 50)
            {
                MessageBox.Show("Имя не может быть длиннее 50 символов");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TBoxPathronic.Text) && !nameRegex.IsMatch(TBoxPathronic.Text))
            {
                MessageBox.Show("Отчество должно содержать только буквы, пробелы и дефисы");
                return false;
            }
            if (TBoxPathronic.Text.Length > 50)
            {
                MessageBox.Show("Отчество не может быть длиннее 50 символов");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TBoxEmail.Text))
            {
                Regex emailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (!emailRegex.IsMatch(TBoxEmail.Text))
                {
                    MessageBox.Show("Введите корректный email");
                    return false;
                }
            }

            // Проверка телефона (цифры, +, -, (), пробел) и ровно 11 цифр
            string cleanPhone = TBoxPhone.Text.Replace("+", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace(" ", "");
            Regex phoneRegex = new Regex(@"^[\d\+\-\s\(\)]+$");

            if (string.IsNullOrWhiteSpace(TBoxPhone.Text) || !phoneRegex.IsMatch(TBoxPhone.Text) || cleanPhone.Length != 10)
            {
                MessageBox.Show("Телефон должен содержать ровно 10 цифр (допустимые символы: +, -, (), пробел)");
                return false;
            }

            // Проверка даты рождения
            if (BirthDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения");
                return false;
            }

            // Проверка пола
            if (ComboGender.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите пол");
                return false;
            }

            return true;
        }

        private void SelectPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            string photosFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Клиенты");
            var dialog = new OpenFileDialog
            {
                Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp",
                InitialDirectory = photosFolder
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    Directory.CreateDirectory(photosFolder);

                    string selectedFile = dialog.FileName;
                    string fileName = System.IO.Path.GetFileName(selectedFile);
                    string destPath = System.IO.Path.Combine(photosFolder, fileName);

                    if (!System.IO.Path.GetDirectoryName(selectedFile).Equals(photosFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        int i = 1;
                        while (File.Exists(destPath))
                        {
                            string nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(fileName);
                            string ext = System.IO.Path.GetExtension(fileName);
                            destPath = System.IO.Path.Combine(photosFolder, $"{nameWithoutExt}_{i++}{ext}");
                        }
                        File.Copy(selectedFile, destPath);
                    }
                    else
                    {
                        destPath = selectedFile;
                    }

                    string relativePath = System.IO.Path.Combine("Клиенты", System.IO.Path.GetFileName(destPath));
                    _selectedPhotoPath = relativePath;

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(destPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ClientImage.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании фото: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                var context = Kozin_LanguageEntities.GetContext();

                if (!_isEditMode)
                {
                    _currentClient = new Client();
                }
                else
                {
                    _currentClient = context.Client.Find(int.Parse(TBoxID.Text));
                }

                _currentClient.LastName = TBoxFirstName.Text;
                _currentClient.FirstName = TBoxLastName.Text;
                _currentClient.Patronymic = TBoxPathronic.Text;
                _currentClient.Email = TBoxEmail.Text;
                _currentClient.Phone = TBoxPhone.Text;
                _currentClient.Birthday = BirthDate.SelectedDate.Value;
                _currentClient.GenderCode = ComboGender.SelectedIndex == 0 ? "м" : "ж";
                _currentClient.RegistrationDate = _isEditMode ? _currentClient.RegistrationDate : DateTime.Now;

                if (!_isEditMode)
                {
                    _currentClient.RegistrationDate = DateTime.Now;
                }

                if (_selectedPhotoPath != null)
                {
                    _currentClient.PhotoPath = _selectedPhotoPath;
                }

                if (!_isEditMode)
                {
                    context.Client.Add(_currentClient);
                }

                context.SaveChanges();

                MessageBox.Show(_isEditMode ? "Данные клиента обновлены!" : "Клиент успешно добавлен!");
                NavigationService.Navigate(new ClientPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void ComboGender_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}