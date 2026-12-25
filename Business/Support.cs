using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Identity;
using SkillMatch.Domain;
using UglyToad.PdfPig;

namespace SkillMatch.Business
{
    public class PasswordHasher
    {
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public string Hash(string raw)
        {
            return _hasher.HashPassword(new User(), raw);
        }

        public bool Matches(string raw, string hash)
        {
            return _hasher.VerifyHashedPassword(new User(), hash, raw) != PasswordVerificationResult.Failed;
        }
    }

    // Wraps the in-process parsing libraries. No external CV service is used.
    public class CvParserAdapter
    {
        public ParsedCv Parse(string fileName, Stream content, List<Skill> catalogue)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            string text;
            if (extension == ".txt")
            {
                using var reader = new StreamReader(content, Encoding.UTF8, true, 1024, true);
                text = reader.ReadToEnd();
            }
            else if (extension == ".pdf")
            {
                text = ReadPdf(content);
            }
            else if (extension == ".docx")
            {
                text = ReadDocx(content);
            }
            else
            {
                throw new InvalidOperationException("Unsupported CV file type.");
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("No text could be read from this CV.");
            }

            return new ParsedCv
            {
                Text = text,
                CandidateSkills = FindSkills(text, catalogue)
            };
        }

        public List<string> FindSkills(string text, List<Skill> catalogue)
        {
            var found = new List<string>();
            foreach (var skill in catalogue)
            {
                if (ContainsSkill(text, skill.SkillName))
                {
                    found.Add(skill.SkillName);
                }
            }
            return found;
        }

        private static bool ContainsSkill(string text, string skillName)
        {
            var pattern = @"(?<![A-Za-z0-9])" + Regex.Escape(skillName) + @"(?![A-Za-z0-9])";
            return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
        }

        private static string ReadPdf(Stream content)
        {
            using var memory = new MemoryStream();
            content.CopyTo(memory);
            memory.Position = 0;
            using var document = PdfDocument.Open(memory);
            var builder = new StringBuilder();
            foreach (var page in document.GetPages())
            {
                builder.AppendLine(page.Text);
            }
            return builder.ToString();
        }

        private static string ReadDocx(Stream content)
        {
            using var memory = new MemoryStream();
            content.CopyTo(memory);
            memory.Position = 0;
            using var document = WordprocessingDocument.Open(memory, false);
            return document.MainDocumentPart?.Document?.Body?.InnerText ?? "";
        }
    }
}
