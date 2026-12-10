using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace COMP1115Lesson8Thu
{
    // change score from "internal" to "public" so rest of the project can access it
    public class Question
    {
        // properties (data)
        // get / set => make property readable (get) and writeable (set)
        public string Title { get; set; }
        public string Answer { get; set; }

        // constructor (method used to create an object from this class)
        public Question(string title, string answer)
        {
            // fill question properties from input parameters
            Title = title;
            Answer = answer;
        }

        // methods (actions / behaviour)
        /// <summary>
        /// check if user's answer is correct / matches question Answer property
        /// </summary>
        /// <param name="userAnswer">user's answer in form</param>
        /// <returns>bool</returns>
        public bool CheckAnswer(string userAnswer)
        {
            if (userAnswer.ToLower() == Answer.ToLower())
            {
                // correct
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
