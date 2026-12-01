using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp8;

namespace VstrechiProgram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            TVstrechi vstrechi = new TVstrechi();
            vstrechi.nazvanie = Convert.ToString(textBoxName.Text);
            vstrechi.vremya = Convert.ToInt32(textBoxTime.Text);   // int, не double
            listBoxMeetings.Items.Add(vstrechi);
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            if (listBoxMeetings.Items.Count == 0)
            {
                labelResult.Text = "Список встреч пуст";
                return;
            }

            int sum = 0;      // сумма числовых частей
            int count = 0;    // количество подходящих элементов

            foreach (var item in listBoxMeetings.Items)
            {
                TVstrechi meeting = item as TVstrechi;
                if (meeting != null && meeting.nazvanie.Length > 5)
                {
                    sum += meeting.vremya;
                    count++;
                }
            }

            if (count > 0)
            {
                double average = (double)sum / count;
                labelResult.Text = $"Среднее: {average:F2} (элементов: {count})";
            }
            else
            {
                labelResult.Text = "Нет элементов со строкой длиннее 5 символов";
            }
        }

        private void buttonDelate_Click(object sender, EventArgs e)
        {
            if (listBoxMeetings.SelectedIndex != -1)
                listBoxMeetings.Items.RemoveAt(listBoxMeetings.SelectedIndex);
            else
                MessageBox.Show("Не выбран элемент в списке", "Информация");
        }
    }
}
