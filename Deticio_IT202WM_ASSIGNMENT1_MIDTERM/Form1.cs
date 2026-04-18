namespace Deticio_IT202WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double GetPercentage(double score, double total)
        {
            if (total == 0)
                throw new DivideByZeroException();
            return (score / total) * 60 + 40;
        }

        private double ParseAndValidate(TextBox scoreBox, TextBox totalBox, string label)
        {
            double score = double.Parse(scoreBox.Text);
            double total = double.Parse(totalBox.Text);

            if (score < 0 || total < 0)
            {
                MessageBox.Show("Values must not be negative. (" + label + ")", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }

            if (score > total)
            {
                MessageBox.Show("Score cannot be greater than Total. (" + label + ")", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }

            return GetPercentage(score, total);
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double[] prelimScores = new double[11];
                double[] midtermScores = new double[11];
                double[] finalsScores = new double[10];

                string[] prelimLabels = {
                    "P-Assignment 1", "P-Assignment 2", "P-Seatwork 1", "P-Seatwork 2", "P-Recitation 1", "P-Recitation 2",
                    "P-Lab 1", "P-Lab 2", "P-Lab 3", "P-Lab 4",
                    "P-Quiz 1", "P-Quiz 2", "P-Quiz 3",
                    "P-Lab Exam 1", "P-Lab Exam 2",
                    "P-Written Exam"
                };

                prelimScores[0] = ParseAndValidate(txtPAssign1Score, txtPAssign1Total, "P-Assignment 1"); if (prelimScores[0] < 0) return;
                prelimScores[1] = ParseAndValidate(txtPAssign2Score, txtPAssign2Total, "P-Assignment 2"); if (prelimScores[1] < 0) return;
                prelimScores[2] = ParseAndValidate(txtPSeat1Score, txtPSeat1Total, "P-Seatwork 1"); if (prelimScores[2] < 0) return;
                prelimScores[3] = ParseAndValidate(txtPSeat2Score, txtPSeat2Total, "P-Seatwork 2"); if (prelimScores[3] < 0) return;
                prelimScores[4] = ParseAndValidate(txtPRecit1Score, txtPRecit1Total, "P-Recitation 1"); if (prelimScores[4] < 0) return;
                prelimScores[5] = ParseAndValidate(txtPRecit2Score, txtPRecit2Total, "P-Recitation 2"); if (prelimScores[5] < 0) return;

                double pClassPerf = 0;
                for (int i = 0; i < 6; i++) pClassPerf += prelimScores[i];
                pClassPerf /= 6;
                txtPClassPerfAvg.Text = pClassPerf.ToString("F2");

                double pLab1 = ParseAndValidate(txtPLab1Score, txtPLab1Total, "P-Lab 1"); if (pLab1 < 0) return;
                double pLab2 = ParseAndValidate(txtPLab2Score, txtPLab2Total, "P-Lab 2"); if (pLab2 < 0) return;
                double pLab3 = ParseAndValidate(txtPLab3Score, txtPLab3Total, "P-Lab 3"); if (pLab3 < 0) return;
                double pLab4 = ParseAndValidate(txtPLab4Score, txtPLab4Total, "P-Lab 4"); if (pLab4 < 0) return;

                double pLabExercise = (pLab1 + pLab2 + pLab3 + pLab4) / 4;
                txtPLabExerciseAvg.Text = pLabExercise.ToString("F2");

                double pQuiz1 = ParseAndValidate(txtPQuiz1Score, txtPQuiz1Total, "P-Quiz 1"); if (pQuiz1 < 0) return;
                double pQuiz2 = ParseAndValidate(txtPQuiz2Score, txtPQuiz2Total, "P-Quiz 2"); if (pQuiz2 < 0) return;
                double pQuiz3 = ParseAndValidate(txtPQuiz3Score, txtPQuiz3Total, "P-Quiz 3"); if (pQuiz3 < 0) return;

                double pQuizzes = (pQuiz1 + pQuiz2 + pQuiz3) / 3;
                txtPQuizzesAvg.Text = pQuizzes.ToString("F2");

                double pLabExam1 = ParseAndValidate(txtPLabExam1Score, txtPLabExam1Total, "P-Lab Exam 1"); if (pLabExam1 < 0) return;
                double pLabExam2 = ParseAndValidate(txtPLabExam2Score, txtPLabExam2Total, "P-Lab Exam 2"); if (pLabExam2 < 0) return;

                double pLabExam = (pLabExam1 + pLabExam2) / 2;
                txtPLabExamAvg.Text = pLabExam.ToString("F2");

                double pWritten = ParseAndValidate(txtPWrittenScore, txtPWrittenTotal, "P-Written Exam"); if (pWritten < 0) return;
                txtPWrittenAvg.Text = pWritten.ToString("F2");

                double prelim = (pClassPerf * 0.10) + (pLabExercise * 0.10) + (pQuizzes * 0.20) + (pLabExam * 0.20) + (pWritten * 0.40);
                txtPrelimGrade.Text = prelim.ToString("F2");

                double mAssign1 = ParseAndValidate(txtMAssign1Score, txtMAssign1Total, "M-Assignment 1"); if (mAssign1 < 0) return;
                double mAssign2 = ParseAndValidate(txtMAssign2Score, txtMAssign2Total, "M-Assignment 2"); if (mAssign2 < 0) return;
                double mSeat1 = ParseAndValidate(txtMSeat1Score, txtMSeat1Total, "M-Seatwork 1"); if (mSeat1 < 0) return;
                double mSeat2 = ParseAndValidate(txtMSeat2Score, txtMSeat2Total, "M-Seatwork 2"); if (mSeat2 < 0) return;
                double mRecit1 = ParseAndValidate(txtMRecit1Score, txtMRecit1Total, "M-Recitation 1"); if (mRecit1 < 0) return;
                double mRecit2 = ParseAndValidate(txtMRecit2Score, txtMRecit2Total, "M-Recitation 2"); if (mRecit2 < 0) return;

                double mClassPerf = (mAssign1 + mAssign2 + mSeat1 + mSeat2 + mRecit1 + mRecit2) / 6;
                txtMClassPerfAvg.Text = mClassPerf.ToString("F2");

                double mLab1 = ParseAndValidate(txtMLab1Score, txtMLab1Total, "M-Lab 1"); if (mLab1 < 0) return;
                double mLab2 = ParseAndValidate(txtMLab2Score, txtMLab2Total, "M-Lab 2"); if (mLab2 < 0) return;
                double mLab3 = ParseAndValidate(txtMLab3Score, txtMLab3Total, "M-Lab 3"); if (mLab3 < 0) return;
                double mLab4 = ParseAndValidate(txtMLab4Score, txtMLab4Total, "M-Lab 4"); if (mLab4 < 0) return;

                double mLabExercise = (mLab1 + mLab2 + mLab3 + mLab4) / 4;
                txtMLabExerciseAvg.Text = mLabExercise.ToString("F2");

                double mQuiz1 = ParseAndValidate(txtMQuiz1Score, txtMQuiz1Total, "M-Quiz 1"); if (mQuiz1 < 0) return;
                double mQuiz2 = ParseAndValidate(txtMQuiz2Score, txtMQuiz2Total, "M-Quiz 2"); if (mQuiz2 < 0) return;
                double mQuiz3 = ParseAndValidate(txtMQuiz3Score, txtMQuiz3Total, "M-Quiz 3"); if (mQuiz3 < 0) return;

                double mQuizzes = (mQuiz1 + mQuiz2 + mQuiz3) / 3;
                txtMQuizzesAvg.Text = mQuizzes.ToString("F2");

                double mLabExam1 = ParseAndValidate(txtMLabExam1Score, txtMLabExam1Total, "M-Lab Exam 1"); if (mLabExam1 < 0) return;
                double mLabExam2 = ParseAndValidate(txtMLabExam2Score, txtMLabExam2Total, "M-Lab Exam 2"); if (mLabExam2 < 0) return;

                double mLabExam = (mLabExam1 + mLabExam2) / 2;
                txtMLabExamAvg.Text = mLabExam.ToString("F2");

                double mWritten = ParseAndValidate(txtMWrittenScore, txtMWrittenTotal, "M-Written Exam"); if (mWritten < 0) return;
                txtMWrittenAvg.Text = mWritten.ToString("F2");

                double midterm = (mClassPerf * 0.10) + (mLabExercise * 0.10) + (mQuizzes * 0.20) + (mLabExam * 0.20) + (mWritten * 0.40);
                txtMidtermGrade.Text = midterm.ToString("F2");

                double fAssign1 = ParseAndValidate(txtFAssign1Score, txtFAssign1Total, "F-Assignment 1"); if (fAssign1 < 0) return;
                double fAssign2 = ParseAndValidate(txtFAssign2Score, txtFAssign2Total, "F-Assignment 2"); if (fAssign2 < 0) return;
                double fSeat1 = ParseAndValidate(txtFSeat1Score, txtFSeat1Total, "F-Seatwork 1"); if (fSeat1 < 0) return;
                double fSeat2 = ParseAndValidate(txtFSeat2Score, txtFSeat2Total, "F-Seatwork 2"); if (fSeat2 < 0) return;
                double fRecit1 = ParseAndValidate(txtFRecit1Score, txtFRecit1Total, "F-Recitation 1"); if (fRecit1 < 0) return;
                double fRecit2 = ParseAndValidate(txtFRecit2Score, txtFRecit2Total, "F-Recitation 2"); if (fRecit2 < 0) return;

                double fClassPerf = (fAssign1 + fAssign2 + fSeat1 + fSeat2 + fRecit1 + fRecit2) / 6;
                txtFClassPerfAvg.Text = fClassPerf.ToString("F2");

                double fLab1 = ParseAndValidate(txtFLab1Score, txtFLab1Total, "F-Lab 1"); if (fLab1 < 0) return;
                double fLab2 = ParseAndValidate(txtFLab2Score, txtFLab2Total, "F-Lab 2"); if (fLab2 < 0) return;
                double fLab3 = ParseAndValidate(txtFLab3Score, txtFLab3Total, "F-Lab 3"); if (fLab3 < 0) return;
                double fLab4 = ParseAndValidate(txtFLab4Score, txtFLab4Total, "F-Lab 4"); if (fLab4 < 0) return;

                double fLabExercise = (fLab1 + fLab2 + fLab3 + fLab4) / 4;
                txtFLabExerciseAvg.Text = fLabExercise.ToString("F2");

                double fQuiz1 = ParseAndValidate(txtFQuiz1Score, txtFQuiz1Total, "F-Quiz 1"); if (fQuiz1 < 0) return;
                double fQuiz2 = ParseAndValidate(txtFQuiz2Score, txtFQuiz2Total, "F-Quiz 2"); if (fQuiz2 < 0) return;
                double fQuiz3 = ParseAndValidate(txtFQuiz3Score, txtFQuiz3Total, "F-Quiz 3"); if (fQuiz3 < 0) return;

                double fQuizzes = (fQuiz1 + fQuiz2 + fQuiz3) / 3;
                txtFQuizzesAvg.Text = fQuizzes.ToString("F2");

                double fPresentation = ParseAndValidate(txtFPresentationScore, txtFPresentationTotal, "F-Presentation"); if (fPresentation < 0) return;
                double fManuscript = ParseAndValidate(txtFManuscriptScore, txtFManuscriptTotal, "F-Manuscript"); if (fManuscript < 0) return;

                double fFinalProject = (fPresentation + fManuscript) / 2;
                txtFFinalProjectAvg.Text = fFinalProject.ToString("F2");

                double fWritten = ParseAndValidate(txtFWrittenScore, txtFWrittenTotal, "F-Final Exam"); if (fWritten < 0) return;
                txtFWrittenAvg.Text = fWritten.ToString("F2");

                double finals = (fClassPerf * 0.05) + (fLabExercise * 0.10) + (fQuizzes * 0.20) + (fFinalProject * 0.25) + (fWritten * 0.40);
                txtFinalsGrade.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalGrade.Text = finalGrade.ToString("F2");

                if (finalGrade >= 75)
                {
                    txtRemarks.Text = "PASSED";
                    txtRemarks.ForeColor = Color.FromArgb(0, 153, 0);
                }
                else
                {
                    txtRemarks.Text = "FAILED";
                    txtRemarks.ForeColor = Color.Red;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.", "Computation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                ClearControls(ctrl);
            }
        }

        private void ClearControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.White;
                }
                if (ctrl.HasChildren)
                    ClearControls(ctrl);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
