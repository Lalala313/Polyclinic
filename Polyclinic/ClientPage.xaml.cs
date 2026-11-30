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

namespace Polyclinic
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        private List<Patients> allPatients;
        private List<Patients> fillteredPatients;


        private int pageSize = 5;
        private int currentPage = 0;
        public ClientPage()
        {
            InitializeComponent();
            var context = PolyclinicEntities.GetContext();
            allPatients = context.Patients.Include(p => p.Addresses).Include(p => p.Appointments.Select(a => a.Doctors)).Include(p => p.Appointments.Select(a => a.MedicalHistory.Select(h => h.Diagnoses))).ToList();

            CBAddress.Items.Add("Все города");

            foreach (var address in allPatients.Select(p => p.Addresses.AddressesCity).Distinct().OrderBy(c => c))
            {
                CBAddress.Items.Add(address);
            }

            CBAddress.SelectedIndex = 0;

            fillteredPatients = allPatients;
            PatientsListView.ItemsSource = fillteredPatients;

            UpdatePatienis();
        }

        private void UpdatePatienis()
        {
            var temp = allPatients;

            string searchText = TBSearch.Text.ToLower();
            if(!string.IsNullOrEmpty(searchText))
            {
                temp = temp.Where(p =>

                // Поиск по ФИО пациента
                (p.PatientsFirstName != null && p.PatientsFirstName.ToLower().Contains(searchText)) ||
                (p.PatientsLastName != null && p.PatientsLastName.ToLower().Contains(searchText)) ||
                (p.PatientsPatronymic != null && p.PatientsPatronymic.ToLower().Contains(searchText)) ||

                // Поиск по диагнозу
                p.Appointments.Any(a =>
                a.MedicalHistory.Any(h =>h.Diagnoses != null && h.Diagnoses.DiagnosesName.ToLower().Contains(searchText))
                ) ||

                // Поиск по ФИО врача
                p.Appointments.Any(a =>
                a.Doctors != null &&(
                    a.Doctors.DoctorsLastName.ToLower().Contains(searchText) ||
                    a.Doctors.DoctorsFirstName.ToLower().Contains(searchText) ||
                    (a.Doctors.DoctorsPatronymic != null &&
                    a.Doctors.DoctorsPatronymic.ToLower().Contains(searchText))))).ToList();
            }

            
            if(CBAddress.SelectedIndex > 0)
            {
                var city = CBAddress.SelectedItem.ToString();
                temp = temp.Where(c => c.Addresses.AddressesCity == city).ToList();
            }

            if(RBGenderFemale.IsChecked.Value)
            {
                temp = temp.Where(g => g.PatientsGender == "Женский").ToList();
            }
            if (RBGenderMale.IsChecked.Value)
            {
                temp = temp.Where(g => g.PatientsGender == "Мужской").ToList();
            }

            fillteredPatients = temp;
            currentPage = 0;
            ShowCurentPage();

        }


        private void ShowCurentPage()
        {
            if (fillteredPatients == null) return;

            int totalPages = (int)Math.Ceiling(fillteredPatients.Count / (decimal)pageSize);

            if (totalPages == 0)
                totalPages = 1;

            // Если после фильтрации страниц стало меньше
            if (currentPage >= totalPages) currentPage = totalPages - 1;

            if (currentPage < 0) currentPage = 0;

            var pageItems = fillteredPatients.Skip(currentPage * pageSize).Take(pageSize).ToList();

            PatientsListView.ItemsSource = pageItems;

            PageLB.Items.Clear();

            for (int i = 1; i <= totalPages; i++)
                PageLB.Items.Add(i);

            PageLB.SelectedIndex = currentPage;
        }


        private void PatientsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdatePatienis();
        }

        private void RBGenderMale_Checked(object sender, RoutedEventArgs e)
        {
            UpdatePatienis();


        }

        private void RBGenderFemale_Checked(object sender, RoutedEventArgs e)
        {
            UpdatePatienis();
        }

        private void CBAddress_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatePatienis();
        }

        private void AddPatientBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditPatientBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var patient = button?.DataContext as Patients;

            if(patient != null)
            {
                Manager.MainFrame.Navigate(new AddEditPage(patient));
            }
        }

        private void DeletePatientBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var patient = button?.DataContext as Patients;

            if (patient != null)
            {
                if (MessageBox.Show("Вы точно хотите удалить пациента?","Подтверждение!", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var context = PolyclinicEntities.GetContext();

                        var patientInDb = context.Patients.FirstOrDefault(p => p.PatientsID == patient.PatientsID);

                        if (patientInDb != null)
                        {

                            if (context.Appointments.Any(a => a.AppointmentsPatientID == patientInDb.PatientsID))
                            {
                                MessageBox.Show("Нельзя удалить пациента, так как у него есть записи на приём.");
                                return;
                            }

                            context.Patients.Remove(patientInDb);
                            context.SaveChanges();

                            MessageBox.Show("Пациент успешно удалён!");
                            Manager.MainFrame.Navigate(new ClientPage());
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void PageLB_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (PageLB.SelectedItem != null)
            {
                currentPage = (int)PageLB.SelectedIndex;
                ShowCurentPage();
            }
        }

        private void LeftDirBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                ShowCurentPage();
            }
        }

        private void RightDirBtn_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling(fillteredPatients.Count / (decimal)pageSize);
            if (currentPage < totalPages - 1)
            {
                currentPage++;
                ShowCurentPage();

            }
        }

        private void AppointmentsBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AppointmentsPage());
        }

        private void AddAppointmentBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var patient = button?.DataContext as Patients;

            if (patient != null)
            {
                Manager.MainFrame.Navigate(new AddEditAppointmentPage(null, patient));
            }
        }
    }
}
