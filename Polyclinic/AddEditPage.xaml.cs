using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;
using Microsoft.Win32;
using System.IO;

namespace Polyclinic
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Patients currentPatient = new Patients();
        private List<Patients> allPatients;
        public AddEditPage(Patients selectedPatient)
        {
            InitializeComponent();
            allPatients = PolyclinicEntities.GetContext().Patients.Include(p => p.Addresses).ToList();
            if (selectedPatient != null)
            {
                currentPatient = selectedPatient;
                DPPatients.SelectedDate = currentPatient.PatientsBirthDate;
            }
            else
            {
                currentPatient = new Patients();
                currentPatient.Addresses = new Addresses();
                DPPatients.SelectedDate = null;
            }
            

            DataContext = currentPatient;
            if (selectedPatient == null)
            {
                DPPatients.SelectedDate = null;
            }

            CBGender.ItemsSource = PolyclinicEntities.GetContext().Patients.Select(p => p.PatientsGender).Distinct().ToList();

            if(currentPatient.PatientsGender  != null) CBGender.Text = currentPatient.PatientsGender.ToString();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(currentPatient.PatientsFirstName)) errors.AppendLine("Введите фамилию!");
            if (string.IsNullOrEmpty(currentPatient.PatientsLastName)) errors.AppendLine("Введите имя!");
            if (currentPatient.PatientsPassport == null || currentPatient.PatientsPassport.Length != 10) errors.AppendLine("Введите корректные пасспортные данные!");
            if (currentPatient.PatientsSNILS == null || currentPatient.PatientsSNILS.Length != 11) errors.AppendLine("Введите корректный СНИЛС!");
            if (currentPatient.PatientsMedicalInsurance == null || currentPatient.PatientsMedicalInsurance.Length != 16) errors.AppendLine("Введите корректный полис!");
            if (CBGender.SelectedItem == null) errors.AppendLine("Выбери пол!");
            
            if (!DPPatients.SelectedDate.HasValue) errors.AppendLine("Выберите дату рождения!");

            
            if (string.IsNullOrEmpty(currentPatient.Addresses.AddressesCity)) errors.AppendLine("Введите город!");
            if (string.IsNullOrEmpty(currentPatient.Addresses.AddressesStreet)) errors.AppendLine("Введите улицу!");
            if (string.IsNullOrEmpty(currentPatient.Addresses.AddressesHouse)) errors.AppendLine("Введите номер дома!");
            if (string.IsNullOrEmpty(currentPatient.Addresses.AddressesApartment)) errors.AppendLine("Введите номер квартиры!");

            if (errors.Length>0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            currentPatient.PatientsBirthDate = DPPatients.SelectedDate.Value;
            try
            {
                var context = PolyclinicEntities.GetContext();

                if(currentPatient.PatientsID == 0)
                {
                    context.Addresses.Add(currentPatient.Addresses);
                    context.SaveChanges();

                    currentPatient.PatientsAddressID = currentPatient.Addresses.AddressesID;

                    context.Patients.Add(currentPatient);
                    context.SaveChanges();

                }

                else
                {
                    //находим пациента в бд, храним то, что изначально есть в бд
                    var patientsInDb = context.Patients.Include(p => p.Addresses).FirstOrDefault(p => p.PatientsID == currentPatient.PatientsID);

                    if (patientsInDb != null) //найден ли пациент
                    {
                        //SetValue копирует значения совпадающих свойств 
                        context.Entry(patientsInDb).CurrentValues.SetValues(currentPatient); //currentPatients - отредактированный

                        if (patientsInDb.Addresses != null && currentPatient.Addresses != null)//обновляем адрес
                        {
                            context.Entry(patientsInDb.Addresses)
                                .CurrentValues.SetValues(currentPatient.Addresses);
                        }

                        patientsInDb.PatientsGender = CBGender.SelectedItem.ToString();
                        patientsInDb.PatientsBirthDate = DPPatients.SelectedDate.Value;
                    }

                }
                context.SaveChanges();
                MessageBox.Show("Данные сохранены!");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении " + ex.Message);
            }


        }


        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Изображение|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == true)
            {
                string fullPath = openFileDialog.FileName;
                string fillName = System.IO.Path.GetFileName(fullPath);

                string projectPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Polyclinic"));

                string photoFolder = System.IO.Path.Combine(projectPath, "images");


                Directory.CreateDirectory(photoFolder);

                string destPath = System.IO.Path.Combine(photoFolder, fillName);

                try
                {
                    File.Copy(fullPath, destPath, true);
                    currentPatient.PatientsPhotoPath = fillName;
                    PatientsImage.Source = new BitmapImage(new Uri(destPath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось изменить фотографию " + ex.Message);
                }
            }
        }
    }

    
}
