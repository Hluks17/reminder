using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Reminder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //creating an instance of a class
        Validate_Reminder reminder = new Validate_Reminder();
        string hold_userTask = string.Empty;

        public MainWindow()
        {
            InitializeComponent();

        }

        private void set_reminder(object sender, RoutedEventArgs e)
        {
            //temp variable to collect user input
           string temp_userTask = user_task.Text.ToString().ToLower();

            if (reminder.validateInput(temp_userTask) != "found"  )
            {
                //show error message
                MessageBox.Show(reminder.validateInput(temp_userTask));
                return;
            }
            //if all validated, then check for the tasks
          
            if (temp_userTask.Contains("add task"))
            {

                //Replace the found task on add task
                string get_description = temp_userTask.Replace("add task","");

                //add task message to the list view
                Chat_append.Items.Add("task added with description " + get_description +"\nWould you like a reminder?");

                //asigning the task to the global variable
                hold_userTask = get_description;

                // MessageBox.Show("task added with description " + get_description);
            }
            else if(temp_userTask.Contains("remind"))
            {
                //check task holder

                if (!string.IsNullOrEmpty(hold_userTask))
                {
                    //get the day in user's input

                    string hold_day = reminder.Get_Days(temp_userTask);

                   //MessageBox.Show("Remind days are " + hold_day + " days");
                    //Chat_append.Items.Add("Reminder set: " + hold_userTask + " " + hold_day + " days");

                    //check if today
                    if(hold_day == "today")
                    {
                        //get message
                        if (reminder.today_date(hold_userTask, hold_day) !="error")
                        {
                            //add to list
                            Chat_append.Items.Add(reminder.today_date(hold_userTask, hold_day));
                        }
                        else
                        {
                            Chat_append.Items.Add("sorry, system chatbot failed to add task.");
                        }
                    }
                    else
                    {
                        //get to calculate the days

                        MessageBox.Show(reminder.get_RemindDate(hold_userTask, hold_day));
                    }
                }
                else
                {
                    //show error message
                    System.Console.Beep();
                    Chat_append.Items.Add("No task was set to remind you");
                }
            }

        }
    }



    //string input = user_task.Text.ToString();

    //if (string.IsNullOrEmpty(input))
    //{
    //    MessageBox.Show("Input cannot be empty.");
    //}
    //else
    //{
    //    MessageBox.Show("Input is successfully captured.");
    //}
}