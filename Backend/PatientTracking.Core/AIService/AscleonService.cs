using Microsoft.Extensions.Configuration;

namespace PatientTracking.Core
{
    public class AscleonService : IAscleonService
    {
        private readonly IConfiguration _config;

        public AscleonService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<AscleonResponseDto> AskToAscleon(AscleonRequestDto request)
        {
            await Task.Delay(200);

            if (request == null || request.Details == null || request.Details.Count == 0)
            {
                return new AscleonResponseDto
                {
                    Diagnosis = "Insufficient data",
                    Confidence = 0.55,
                    RiskLevel = "Middle",
                    AscleonRemarks = "No clinical details were provided. Please include complaint, doctor diagnosis, and remarks to generate a meaningful assessment."
                };
            }

            var age = CalculateAge(request.Birthdate, DateTime.UtcNow);

            // Use the most recent diagnosis entry (best reflects current situation)
            var latest = request.Details
                .OrderByDescending(d => d.DiagnosisDate)
                .First();

            var corpus = BuildCorpus(latest);

            var result = Evaluate(corpus, age);

            return result;
        }

        private static int CalculateAge(DateTime birthdate, DateTime nowUtc)
        {
            var today = nowUtc.Date;
            var b = birthdate.Date;

            var age = today.Year - b.Year;
            if (b > today.AddYears(-age)) age--;
            if (age < 0) age = 0;
            return age;
        }

        private static string BuildCorpus(Detail d)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(d.ComplaintOfPatient)) parts.Add(d.ComplaintOfPatient);
            if (!string.IsNullOrWhiteSpace(d.DiagnosisOfDoctor)) parts.Add(d.DiagnosisOfDoctor);
            if (!string.IsNullOrWhiteSpace(d.DoctorRemarks)) parts.Add(d.DoctorRemarks);

            return string.Join(" | ", parts).ToLowerInvariant();
        }

        private static AscleonResponseDto Evaluate(string text, int age)
        {
            // Red flags that escalate risk
            bool breathingRedFlag = HasAny(text, "shortness of breath", "breathing difficulty", "dyspnea", "cyanosis", "blue lips", "wheezing");
            bool neuroRedFlag = HasAny(text, "seizure", "confusion", "stiff neck", "worst headache", "sudden severe headache");
            bool dehydrationRedFlag = HasAny(text, "dehydration", "not urinating", "no urine", "dry mouth", "lethargy");
            bool chestRedFlag = HasAny(text, "chest pain", "pressure in chest", "tightness in chest");

            // Candidate list (deterministic scoring)
            var candidates = new List<(string Key, string Label, double Confidence)>();

            // URI (viral)
            if (HasAny(text, "fever", "cough", "nasal congestion", "runny nose", "sore throat", "upper respiratory", "common cold"))
            {
                var conf = 0.78 + (age <= 12 ? 0.05 : 0.0);
                candidates.Add(("uri", "Acute viral upper respiratory infection (URI)", Clamp(conf, 0.55, 0.92)));
            }

            // Pharyngitis
            if (HasAny(text, "sore throat") && HasAny(text, "fever"))
                candidates.Add(("pharyngitis", "Acute pharyngitis", 0.75));

            // GERD
            if (HasAny(text, "heartburn", "acid reflux", "reflux", "regurgitation", "gerd"))
            {
                var conf = HasAny(text, "gerd") ? 0.85 : 0.80;
                candidates.Add(("gerd", "Gastroesophageal reflux disease (GERD)", conf));
            }

            // Migraine
            if (HasAny(text, "migraine") || (HasAny(text, "headache") && HasAny(text, "nausea", "photophobia", "light sensitivity")))
            {
                var conf = HasAny(text, "migraine") ? 0.83 : 0.77;
                candidates.Add(("migraine", "Migraine", conf));
            }

            // Anemia
            if (HasAny(text, "iron deficiency", "anemia") || (HasAny(text, "fatigue", "pale") && HasAny(text, "low iron", "weakness")))
            {
                var conf = HasAny(text, "anemia") ? 0.80 : 0.74;
                candidates.Add(("anemia", "Iron deficiency anemia", conf));
            }

            // Osteoarthritis (older preference)
            if (age >= 35 && HasAny(text, "knee pain", "osteoarthritis", "joint pain", "stiffness"))
                candidates.Add(("oa", "Knee osteoarthritis (mild)", 0.72));

            // Anxiety-related chest pain (only as a soft suggestion)
            if (HasAny(text, "anxiety", "panic", "stress") && HasAny(text, "chest pain"))
                candidates.Add(("anxiety", "Non-cardiac chest pain (possible anxiety-related)", 0.70));

            // Fallback
            if (candidates.Count == 0)
                candidates.Add(("nonspecific", "Non-specific symptoms - clinical evaluation recommended", 0.66));

            // Pick highest confidence
            var best = candidates.OrderByDescending(c => c.Confidence).First();

            // Risk logic
            string risk = "Low";
            if (breathingRedFlag || neuroRedFlag) risk = "High";
            else if (chestRedFlag || dehydrationRedFlag) risk = "Middle";
            else if (age <= 3 && HasAny(text, "fever")) risk = "Middle"; // toddlers with fever: closer monitoring

            var remarks = BuildRemarks(best.Key, best.Label, risk, age, text);

            return new AscleonResponseDto
            {
                Diagnosis = best.Label,
                Confidence = Math.Round(best.Confidence, 2),
                RiskLevel = risk,
                AscleonRemarks = remarks
            };
        }

        private static string BuildRemarks(string key, string label, string risk, int age, string text)
        {
            var redFlags = new List<string>();

            if (HasAny(text, "shortness of breath", "breathing difficulty", "cyanosis", "blue lips", "wheezing"))
                redFlags.Add("breathing difficulty / wheezing / blue lips");
            if (HasAny(text, "seizure", "confusion", "stiff neck", "worst headache", "sudden severe headache"))
                redFlags.Add("neurological warning signs");
            if (HasAny(text, "dehydration", "not urinating", "no urine", "dry mouth", "lethargy"))
                redFlags.Add("dehydration or lethargy");
            if (HasAny(text, "chest pain", "pressure in chest", "tightness in chest"))
                redFlags.Add("chest pain");

            var rf = redFlags.Count > 0 ? string.Join(", ", redFlags) : "none reported";

            var nextSteps = key switch
            {
                "uri" => "Supportive care is usually sufficient (rest, fluids). Use antipyretics for fever if needed. Seek medical care if symptoms worsen or persist beyond 5–7 days.",
                "pharyngitis" => "Hydration and symptomatic treatment are recommended. Consider clinical evaluation for bacterial testing if high fever or severe throat pain persists.",
                "gerd" => "Dietary modifications are advised (avoid late meals and trigger foods). Consider evaluation if symptoms persist or weight loss/vomiting occurs.",
                "migraine" => "Maintain regular sleep and hydration. Avoid known triggers. Seek evaluation if headaches become sudden/severe or are accompanied by neurological symptoms.",
                "anemia" => "Consider lab evaluation (CBC, ferritin). Nutritional adjustments and iron therapy may be required under medical guidance.",
                "oa" => "Physical therapy and strengthening exercises can help. Consider evaluation if swelling, locking, or persistent pain occurs.",
                "anxiety" => "If cardiac causes are excluded, stress management and follow-up may be beneficial. Seek urgent care for severe chest pain or breathing difficulty.",
                _ => "A clinical evaluation is recommended to clarify the diagnosis."
            };

            var ageNote = age <= 12
                ? "Pediatric note: monitor hydration and breathing closely."
                : "Monitor symptoms and follow up if they persist.";

            return $"Likely condition: {label}. Risk level: {risk}. Red flags to watch: {rf}. {nextSteps} {ageNote}";
        }

        private static bool HasAny(string text, params string[] terms)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            foreach (var t in terms)
            {
                if (text.Contains(t, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static double Clamp(double v, double min, double max)
            => v < min ? min : (v > max ? max : v);
    }
}
