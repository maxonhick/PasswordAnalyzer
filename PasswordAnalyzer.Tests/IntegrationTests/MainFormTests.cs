using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Windows.Forms;
using PasswordSecurityAnalyzer.GUI;
using System.IO;

namespace PasswordAnalyzer.Tests.IntegrationTests
{
    [TestClass]
    public class MainFormTests
    {
        private MainForm _form;

        [TestInitialize]
        public void Setup()
        {
            _form = new MainForm();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _form.Dispose();
        }

        [TestMethod]
        public void MainForm_Initialization_ComponentsCreated()
        {
            Assert.IsNotNull(_form, "Form should be created");
        }

        [TestMethod]
        public void PasswordTextBox_InitialState_IsEmpty()
        {
            var textBox = FindControl<TextBox>(_form, "txtPasswordToCheck");

            Assert.IsNotNull(textBox, "Password textbox should exist");
            Assert.AreEqual("", textBox.Text, "Password textbox should be empty initially");
        }

        [TestMethod]
        public void GeneratePasswordButton_InitialState_IsEnabled()
        {
            var button = FindControl<Button>(_form, "btnGenerateRandom");

            Assert.IsNotNull(button, "Generate button should exist");
            Assert.IsTrue(button.Enabled, "Generate button should be enabled");
        }

        [TestMethod]
        public void ProgressBar_InitialState_IsZero()
        {
            var progressBar = FindControl<ProgressBar>(_form, "progressBarStrength");

            Assert.IsNotNull(progressBar, "Progress bar should exist");
            Assert.AreEqual(0, progressBar.Value, "Progress bar should start at 0");
        }

        private T? FindControl<T>(Control parent, string name) where T : Control
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name == name && control is T result)
                    return result;

                var childResult = FindControl<T>(control, name);
                if (childResult != null)
                    return childResult;
            }
            return null;
        }
    }
}