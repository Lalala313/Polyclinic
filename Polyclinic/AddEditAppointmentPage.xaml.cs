using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Polyclinic
{
    public partial class AddEditAppointmentPage : Page
    {
        private Appointments currentAppointment;
        private bool isEdit;
        private List<Doctors> allDoctors;

        public AddEditAppointmentPage(Appointments appointment = null, Patients patient = null)
        {
            InitializeComponent();

            currentAppointment = appointment;
            isEdit = appointment != null;

            LoadData();

            if (isEdit)
            {
                TBTitle.Text = "Редактирование записи на приём";
                LoadAppointmentInfo();
            }
            else
            {
                TBTitle.Text = "Добавление записи на приём";
                StatusCB.SelectedIndex = 0;
                DPAppointmentDate.DisplayDateStart = DateTime.Today;
                DPAppointmentDate.SelectedDate = DateTime.Today;

                if (patient != null)
                {
                    PatientsCB.SelectedValue = patient.PatientsID;
                }

            }
        }

        private void LoadData()
        {
            var context = PolyclinicEntities.GetContext();

            PatientsCB.ItemsSource = context.Patients.OrderBy(p => p.PatientsLastName).ToList();

            allDoctors = context.Doctors.OrderBy(d => d.DoctorsLastName).ToList();

            DoctorsCB.ItemsSource = allDoctors;

            StatusCB.Items.Add("Запланирован");
            StatusCB.Items.Add("Состоялся");
            StatusCB.Items.Add("Отменён");

            
        }
        private void UpdateAvailableTimes()
        {
            if (DoctorsCB.SelectedItem == null ||
                DPAppointmentDate.SelectedDate == null)
            {
                return;
            }

            int doctorId = (int)DoctorsCB.SelectedValue;

            DateTime selectedDate = DPAppointmentDate.SelectedDate.Value.Date;

            DateTime nextDate = selectedDate.AddDays(1);

            var context = PolyclinicEntities.GetContext();

            int currentId = isEdit ? currentAppointment.AppointmentsID : 0;

            var busyTimes = context.Appointments
                .Where(a => a.AppointmentsDoctorID == doctorId &&
                            a.AppointmentsDateTime >= selectedDate &&
                            a.AppointmentsDateTime < nextDate &&
                            a.AppointmentsStatus != "Отменён" &&
                            a.AppointmentsID != currentId).Select(a => a.AppointmentsDateTime).ToList();

            TimeCB.Items.Clear();

            for (int hour = 8; hour <= 18; hour++)
            {
                string time1 = $"{hour:00}:00";

                bool busy1 = busyTimes.Any(a => a.ToString("HH:mm") == time1) || IsPastTime(selectedDate, time1);

                if (!busy1)
                {
                    TimeCB.Items.Add(time1);
                }

                if (hour != 18)
                {
                    string time2 = $"{hour:00}:30";

                    bool busy2 = busyTimes.Any(a => a.ToString("HH:mm") == time2) || IsPastTime(selectedDate, time2);

                    if (!busy2)
                    {
                        TimeCB.Items.Add(time2);
                    }
                }
            }

            TimeCB.SelectedIndex = -1;
        }

        // Время уже прошло (кроме времени самой редактируемой записи)
        private bool IsPastTime(DateTime date, string time)
        {
            DateTime slot = date + TimeSpan.Parse(time);

            if (isEdit && slot == currentAppointment.AppointmentsDateTime)
                return false;

            return slot < DateTime.Now;
        }

        private void LoadAppointmentInfo()
        {
            PatientsCB.SelectedValue = currentAppointment.AppointmentsPatientID;

            DoctorsCB.SelectedValue = currentAppointment.AppointmentsDoctorID;

            DPAppointmentDate.SelectedDate = currentAppointment.AppointmentsDateTime.Date;

            UpdateAvailableTimes();

            TimeCB.SelectedItem =currentAppointment.AppointmentsDateTime.ToString("HH:mm");
            StatusCB.SelectedItem = currentAppointment.AppointmentsStatus;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PatientsCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите пациента.");
                return;
            }

            if (DoctorsCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите врача.");
                return;
            }

            if (DPAppointmentDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату приёма.");
                return;
            }

            if (TimeCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите время приёма.");
                return;
            }

            if (StatusCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус записи.");
                return;
            }

            int patientId = (int)PatientsCB.SelectedValue;
            int doctorId = (int)DoctorsCB.SelectedValue;

            TimeSpan appointmentTime = TimeSpan.Parse(TimeCB.SelectedItem.ToString());

            DateTime appointmentDateTime = DPAppointmentDate.SelectedDate.Value.Date + appointmentTime;

            if (appointmentDateTime < DateTime.Now && (!isEdit || appointmentDateTime != currentAppointment.AppointmentsDateTime))
            {
                MessageBox.Show("Нельзя записаться на прошедшие дату или время.");
                return;
            }

            string status = StatusCB.SelectedItem.ToString();

            var context = PolyclinicEntities.GetContext();

            // Проверка, свободно ли время у врача
            int currentId = isEdit ? currentAppointment.AppointmentsID : 0;

            bool doctorBusy = context.Appointments.Any(a => a.AppointmentsDoctorID == doctorId && a.AppointmentsDateTime == appointmentDateTime && a.AppointmentsStatus != "Отменён" && a.AppointmentsID != currentId);

            if (doctorBusy)
            {
                MessageBox.Show("У выбранного врача уже есть запись на это время.");
                return;
            }

            if (isEdit)
            {
                // Получаем запись из базы данных
                var appointmentInDb = context.Appointments.FirstOrDefault(a => a.AppointmentsID == currentAppointment.AppointmentsID);

                if (appointmentInDb == null)
                {
                    MessageBox.Show("Запись не найдена.");
                    return;
                }

                appointmentInDb.AppointmentsPatientID = patientId;
                appointmentInDb.AppointmentsDoctorID = doctorId;
                appointmentInDb.AppointmentsDateTime = appointmentDateTime;
                appointmentInDb.AppointmentsStatus = status;
            }
            else
            {
                Appointments newAppointment = new Appointments();

                newAppointment.AppointmentsPatientID = patientId;
                newAppointment.AppointmentsDoctorID = doctorId;
                newAppointment.AppointmentsDateTime = appointmentDateTime;
                newAppointment.AppointmentsStatus = status;

                context.Appointments.Add(newAppointment);
            }

            try
            {
                context.SaveChanges();

                MessageBox.Show("Запись успешно сохранена.");

                Manager.MainFrame.Navigate(new AppointmentsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }


        private void DPAppointmentDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAvailableTimes();
        }

        private void DoctorsCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAvailableTimes();
        }

        private void DoctorsCB_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            DoctorsCB.IsDropDownOpen = true;
        }

        private void DoctorsCB_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Up)
                return;

            string search = DoctorsCB.Text;

            DoctorsCB.SelectedItem = null;
            DoctorsCB.SelectedValue = null;

            var filteredDoctors = allDoctors.Where(d => d.DoctorsFullName.ToLower().Contains(search.ToLower().Trim()) || d.DoctorsJobTitle.ToLower().Contains(search.ToLower().Trim())).ToList();

            DoctorsCB.ItemsSource = filteredDoctors;

            DoctorsCB.Text = search;

            DoctorsCB.IsDropDownOpen = true;
        }

    }
}
