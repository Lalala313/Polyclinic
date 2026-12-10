using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace Polyclinic
{
    public partial class MedicalHistoryPage : Page
    {
        private Appointments currentAppointment;
        private MedicalHistory currentHistory;

        public MedicalHistoryPage(Appointments appointment)
        {
            InitializeComponent();

            currentAppointment = appointment;

            LoadHistory();
        }

        private void LoadHistory()
        {
            var context = PolyclinicEntities.GetContext();

            currentAppointment = context.Appointments.Include(a => a.Patients).Include(a => a.Doctors).FirstOrDefault(a => a.AppointmentsID == currentAppointment.AppointmentsID);

            if (currentAppointment == null)
            {
                MessageBox.Show("Запись на приём не найдена.");
                Manager.MainFrame.GoBack();
                return;
            }

            TBPatient.Text = currentAppointment.Patients.PatientsFullName;
            TBDoctor.Text = currentAppointment.Doctors.DoctorsFullName + " (" + currentAppointment.Doctors.DoctorsJobTitle + ")";

            TBDate.Text = currentAppointment.AppointmentsDateTime.ToString("dd.MM.yyyy HH:mm");

            currentHistory = context.MedicalHistory.Include(h => h.Diagnoses).FirstOrDefault(h => h.MedicalHistoryAppointmentID == currentAppointment.AppointmentsID);

            if (currentHistory == null)
            {
                TBDiagnosis.Text = "Не указан";
                TBTreatment.Text = "Не указано";
                TBTypeOfTreatment.Text = "Не указан";

                EditHistoryBtn.Content = "Добавить медицинскую историю";
            }
            else
            {
                TBDiagnosis.Text = currentHistory.Diagnoses.DiagnosesName;
                TBTreatment.Text = currentHistory.MedicalHistoryTreatment;
                TBTypeOfTreatment.Text = currentHistory.MedicalHistoryTypeOfTreatment;

                EditHistoryBtn.Content = "Редактировать медицинскую историю";
            }
        }

        private void EditHistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentHistory != null && currentAppointment.AppointmentsDateTime.Date != System.DateTime.Today)
            {
                MessageBox.Show("Редактировать можно только записи за сегодня");
                return;
            }

            Manager.MainFrame.Navigate(new AddEditMedicalHistoryPage(currentAppointment, currentHistory));
        }

    }
}