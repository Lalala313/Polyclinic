using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace Polyclinic
{
    public partial class AppointmentsPage : Page
    {
        private List<Appointments> allAppointments;

        public AppointmentsPage()
        {
            InitializeComponent();

            CBStatus.Items.Add("Все статусы");
            CBStatus.Items.Add("Запланирован");
            CBStatus.Items.Add("Состоялся");
            CBStatus.Items.Add("Отменён");

            CBStatus.SelectedIndex = 0;

            LoadAppointments();
        }

        // Загрузка записей
        private void LoadAppointments()
        {
            var context = PolyclinicEntities.GetContext();

            allAppointments = context.Appointments.Include(a => a.Patients).Include(a => a.Doctors).OrderBy(a => a.AppointmentsDateTime).ToList();

            UpdateAppointments();
        }

        // Поиск и фильтрация
        private void UpdateAppointments()
        {
            if (allAppointments == null)
                return;

            string search = TBSearch.Text.ToLower();

            var filteredAppointments = allAppointments.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                filteredAppointments = filteredAppointments.Where(a =>a.Patients.PatientsFullName.ToLower().Contains(search) || a.Doctors.DoctorsFullName.ToLower().Contains(search) || a.Doctors.DoctorsJobTitle.ToLower().Contains(search));
            }

            if (CBStatus.SelectedIndex > 0)
            {
                string status = CBStatus.SelectedItem.ToString();

                filteredAppointments = filteredAppointments.Where(a => a.AppointmentsStatus == status);
            }

            AppointmentsListView.ItemsSource = filteredAppointments.ToList();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAppointments();
        }

        private void CBStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAppointments();
        }

        private void EditAppointmentBtn_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as Button).Tag as Appointments;

            if (appointment == null) return;

            if (appointment.AppointmentsDateTime.Date < DateTime.Today)
            {
                MessageBox.Show("Редактировать можно только записи на сегодня и будущие даты");
                return;
            }

            Manager.MainFrame.Navigate(new AddEditAppointmentPage(appointment));
        }
        private void MedicalHistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as Button).Tag as Appointments;

            if (appointment == null) return;

            if (appointment.AppointmentsStatus != "Состоялся")
            {
                MessageBox.Show("Медицинскую историю можно добавить только после состоявшегося приёма.");
                return;
            }

            Manager.MainFrame.Navigate(new MedicalHistoryPage(appointment));
        }
    }
}