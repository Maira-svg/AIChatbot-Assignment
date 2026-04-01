using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace AIChatbot
{
    public partial class Form1 : Form
    {
        private TextBox txtInput;
        private Button btnAnalyze;
        private RichTextBox rtxtResult;
        private Label lblStatus;

        private MLContext mlContext;
        private ITransformer model;
        private PredictionEngine<SentimentData, SentimentPrediction> predictionEngine;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            LoadModel();
        }

        private void SetupUI()
        {
            this.Text = "🔍 AI Sentiment Analyzer";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 40);

            // Title
            var lblTitle = new Label
            {
                Text = "🔍 AI Sentiment Analyzer",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                Size = new Size(660, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Input
            var lblInput = new Label
            {
                Text = "Enter your text:",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(20, 80),
                Size = new Size(660, 25)
            };

            txtInput = new TextBox
            {
                Location = new Point(20, 110),
                Size = new Size(660, 100),
                Font = new Font("Segoe UI", 11),
                Multiline = true,
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Analyze Button
            btnAnalyze = new Button
            {
                Text = "🔍 Analyze Sentiment",
                Location = new Point(20, 220),
                Size = new Size(660, 45),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnAnalyze.Click += BtnAnalyze_Click;

            // Result
            var lblResult = new Label
            {
                Text = "Analysis Result:",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(20, 280),
                Size = new Size(660, 25)
            };

            rtxtResult = new RichTextBox
            {
                Location = new Point(20, 310),
                Size = new Size(660, 150),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Status
            lblStatus = new Label
            {
                Text = "✅ Ready | Type text and click Analyze",
                Location = new Point(20, 470),
                Size = new Size(660, 30),
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 9)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInput);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnAnalyze);
            this.Controls.Add(lblResult);
            this.Controls.Add(rtxtResult);
            this.Controls.Add(lblStatus);
        }

        private void LoadModel()
        {
            try
            {
                mlContext = new MLContext();

                // Create sample data if it doesn't exist
                string csvPath = CreateSampleData();

                // Load dataset from CSV
                IDataView data = LoadDataFromCsv(csvPath);

                if (data == null)
                {
                    throw new Exception("Failed to load data from CSV file");
                }

                // Check if data has rows
                var rowCount = data.GetRowCount();
                if (rowCount == 0)
                {
                    throw new Exception("No data rows found in the CSV file");
                }

                // Build pipeline
                var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                    .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                        labelColumnName: "Label",
                        featureColumnName: "Features"));

                // Train model
                model = pipeline.Fit(data);

                // Create prediction engine
                predictionEngine = mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);

                // Test the model with a sample
                TestModel();

                lblStatus.Text = "✅ Model loaded and trained successfully!";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Error loading model: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show($"Error loading model: {ex.Message}\n\nPlease check that you have the required NuGet packages installed.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private IDataView LoadDataFromCsv(string csvPath)
        {
            try
            {
                // Define the data loading options
                var loader = mlContext.Data.CreateTextLoader<SentimentData>(
                    hasHeader: true,
                    separatorChar: ',',
                    allowQuoting: true,
                    trimWhitespace: true);

                return loader.Load(csvPath);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error loading CSV: {ex.Message}";
                return null;
            }
        }

        private string CreateSampleData()
        {
            string csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sentiment_data.csv");

            // Check if file already exists and has content
            if (File.Exists(csvPath) && new FileInfo(csvPath).Length > 0)
            {
                return csvPath;
            }

            // Create sample sentiment data
            var sampleData = new[]
            {
                new SentimentData { Text = "I love this product! It's amazing.", Label = true },
                new SentimentData { Text = "This is terrible, I hate it.", Label = false },
                new SentimentData { Text = "Great experience, highly recommended!", Label = true },
                new SentimentData { Text = "Worst purchase ever, very disappointed.", Label = false },
                new SentimentData { Text = "Not bad, could be better though.", Label = true },
                new SentimentData { Text = "Absolutely fantastic! Love it!", Label = true },
                new SentimentData { Text = "Poor quality, waste of money.", Label = false },
                new SentimentData { Text = "Works great! Very satisfied.", Label = true },
                new SentimentData { Text = "Disappointing, doesn't work as expected.", Label = false },
                new SentimentData { Text = "Excellent service and support.", Label = true },
                new SentimentData { Text = "This is awesome!", Label = true },
                new SentimentData { Text = "Very bad experience.", Label = false }
            };

            // Save to CSV
            try
            {
                using (var writer = new StreamWriter(csvPath))
                {
                    writer.WriteLine("Text,Label");
                    foreach (var item in sampleData)
                    {
                        // Escape quotes in text
                        string escapedText = item.Text.Replace("\"", "\"\"");
                        writer.WriteLine($"\"{escapedText}\",{item.Label.ToString().ToLower()}");
                    }
                }
                lblStatus.Text = "✅ Created sample sentiment data file";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"⚠️ Could not create sample data: {ex.Message}";
            }

            return csvPath;
        }

        private void TestModel()
        {
            try
            {
                var testTexts = new[]
                {
                    "I love this!",
                    "This is terrible"
                };

                foreach (var text in testTexts)
                {
                    var testPrediction = predictionEngine.Predict(new SentimentData { Text = text });
                    Console.WriteLine($"Test: '{text}' -> Sentiment: {(testPrediction.Prediction ? "Positive" : "Negative")}, Confidence: {testPrediction.Probability:P2}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex.Message}");
            }
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter some text!", "Input Required");
                return;
            }

            if (predictionEngine == null)
            {
                MessageBox.Show("Model not loaded properly. Please restart the application.", "Error");
                return;
            }

            lblStatus.Text = "🤔 Analyzing...";
            lblStatus.ForeColor = Color.Yellow;
            Application.DoEvents();

            try
            {
                // Predict sentiment
                var prediction = predictionEngine.Predict(new SentimentData { Text = input });

                string sentiment = prediction.Prediction ? "😊 POSITIVE" : "😞 NEGATIVE";
                float confidence = prediction.Probability * 100;

                rtxtResult.Clear();
                rtxtResult.SelectionColor = prediction.Prediction ? Color.LightGreen : Color.Salmon;
                rtxtResult.AppendText($"📊 Sentiment: {sentiment}\n\n");
                rtxtResult.AppendText($"📈 Confidence: {confidence:F2}%\n\n");
                rtxtResult.AppendText($"💡 Analysis: ");
                rtxtResult.AppendText(prediction.Prediction ?
                    "The text expresses positive sentiment. Great!" :
                    "The text expresses negative sentiment. Hope things improve!");

                lblStatus.Text = "✅ Analysis complete!";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Analysis failed!";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show($"Error during analysis: {ex.Message}", "Error");
            }
        }
    }

    // Data classes with proper column mapping
    public class SentimentData
    {
        [LoadColumn(0)]
        public string Text { get; set; }

        [LoadColumn(1)]
        public bool Label { get; set; }
    }

    public class SentimentPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }

        [ColumnName("Probability")]
        public float Probability { get; set; }

        [ColumnName("Score")]
        public float Score { get; set; }
    }
}
