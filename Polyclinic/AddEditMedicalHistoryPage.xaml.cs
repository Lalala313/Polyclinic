using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Polyclinic
{
    public partial class AddEditMedicalHistoryPage : Page
    {
        private Appointments currentAppointment;
        private MedicalHistory currentHistory;
        private bool isEdit;

        public AddEditMedicalHistoryPage(
            Appointments appointment,
            MedicalHistory history = null)
        {
            InitializeComponent();

            currentAppointment = appointment;
            currentHistory = history;
            isEdit = history != null;

            LoadData();

            TBPatient.Text = currentAppointment.Patients.PatientsFullName;
            TBDoctor.Text = currentAppointment.Doctors.DoctorsFullName;

            if (isEdit)
            {
                TBTitle.Text = "Редактирование медицинской истории";

                DiagnosisCB.SelectedValue = currentHistory.MedicalHistoryDiagnosesID;

                TBTreatment.Text = currentHistory.MedicalHistoryTreatment;

                TypeOfTreatmentCB.SelectedItem = currentHistory.MedicalHistoryTypeOfTreatment;
            }
            else
            {
                TBTitle.Text = "Добавление медицинской истории";
            }
        }

        private void LoadData()
        {
            var context = PolyclinicEntities.GetContext();

            DiagnosisCB.ItemsSource = context.Diagnoses.OrderBy(d => d.DiagnosesName).ToList();

            TypeOfTreatmentCB.Items.Add("Амбулаторное лечение");
            TypeOfTreatmentCB.Items.Add("Стационарное лечение");
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DiagnosisCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите диагноз.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TBTreatment.Text))
            {
                MessageBox.Show("Введите лечение и рекомендации.");
                return;
            }

            if (TypeOfTreatmentCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип лечения.");
                return;
            }

            var context = PolyclinicEntities.GetContext();

            // Проверяем, что приём состоялся
            var appointmentInDb = context.Appointments.FirstOrDefault(a =>a.AppointmentsID == currentAppointment.AppointmentsID);

            if (appointmentInDb == null ||appointmentInDb.AppointmentsStatus != "Состоялся")
            {
                MessageBox.Show("Нельзя добавить медицинскую историю: приём ещё не состоялся.");
                return;
            }

            int diagnosisId = (int)DiagnosisCB.SelectedValue;
            string treatment = TBTreatment.Text.Trim();
            string typeOfTreatment = TypeOfTreatmentCB.SelectedItem.ToString();

            if (isEdit)
            {
                var historyInDb = context.MedicalHistory.FirstOrDefault(h => h.MedicalHistoryID == currentHistory.MedicalHistoryID);

                if (historyInDb == null)
                {
                    MessageBox.Show("Медицинская история не найдена.");
                    return;
                }

                historyInDb.MedicalHistoryDiagnosesID = diagnosisId;
                historyInDb.MedicalHistoryTreatment = treatment;
                historyInDb.MedicalHistoryTypeOfTreatment = typeOfTreatment;
            }
            else
            {
                // Не допускаем повторное создание истории для этого приёма
                bool historyExists = context.MedicalHistory.Any(h => h.MedicalHistoryAppointmentID == currentAppointment.AppointmentsID);

                if (historyExists)
                {
                    MessageBox.Show("Для этого приёма медицинская история уже существует.");
                    return;
                }

                MedicalHistory newHistory = new MedicalHistory();

                newHistory.MedicalHistoryAppointmentID = currentAppointment.AppointmentsID;

                newHistory.MedicalHistoryDiagnosesID = diagnosisId;
                newHistory.MedicalHistoryTreatment = treatment;
                newHistory.MedicalHistoryTypeOfTreatment = typeOfTreatment;

                context.MedicalHistory.Add(newHistory);
            }

            try
            {
                context.SaveChanges();

                MessageBox.Show("Медицинская история успешно сохранена.");

                Manager.MainFrame.Navigate(new MedicalHistoryPage(currentAppointment));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

    }
}