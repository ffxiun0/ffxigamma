/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ffxigamma {
    public class IniFile {
        private const int defaultBufferSize = 1024;
        private static readonly Encoding defaultEncoding = new UTF8Encoding(false, true);

        private List<Section> _sections;
        private Encoding _encoding;

        public IniFile(Encoding encoding = null) {
            _encoding = encoding ?? defaultEncoding;
            _sections = new List<Section>() { new Section(null) };
        }

        public IniFile(Stream stream, Encoding encoding = null) {
            (_sections, _encoding) = Load(stream, encoding ?? defaultEncoding);
        }

        public IniFile(string path, Encoding encoding = null) {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)) {
                (_sections, _encoding) = Load(fs, encoding ?? defaultEncoding);
            }
        }

        private static (List<Section>, Encoding) Load(Stream stream, Encoding encoding) {
            var currentSection = new Section(null); // non-section texts
            var sections = new List<Section>() { currentSection };

            using (var sr = new StreamReader(stream, encoding, true, defaultBufferSize, true)) {
                for (var line = sr.ReadLine(); line != null; line = sr.ReadLine()) {
                    var trimmedLine = line.Trim();

                    // empty or comment
                    if (trimmedLine.Length == 0 || trimmedLine[0] == ';') {
                        currentSection.Add(new PlainText(line));
                        continue;
                    }

                    // [section]
                    if (trimmedLine[0] == '[') {
                        var end = trimmedLine.IndexOf(']');
                        if (end != -1) {
                            var name = trimmedLine.Substring(1, end - 1).Trim();
                            var tail = trimmedLine.Substring(end + 1);
                            currentSection = new Section(name, tail);
                            sections.Add(currentSection);
                        } else {
                            currentSection.Add(new PlainText(line));
                        }
                        continue;
                    }

                    // key = value
                    var pivot = trimmedLine.IndexOf('=');
                    if (pivot != -1) {
                        var key = trimmedLine.Substring(0, pivot).Trim();
                        var value = trimmedLine.Substring(pivot + 1).Trim();
                        currentSection.Add(new KeyValue(key, value));
                        continue;
                    }

                    // unknown text
                    currentSection.Add(new PlainText(line));
                }

                encoding = sr.CurrentEncoding;
            }

            return (sections, encoding);
        }

        public void Save(Stream stream, Encoding encoding = null) {
            var enc = encoding ?? _encoding;

            using (var sw = new StreamWriter(stream, enc, defaultBufferSize, true)) {
                foreach (var section in _sections)
                    section.Write(sw);
            }
        }

        public void Save(string path, Encoding encoding = null, bool setOwnerToCurrentUser = false) {
            var fullPath = Path.GetFullPath(path);
            var dir = Path.GetDirectoryName(fullPath);
            var tmp = Path.Combine(dir, Path.GetRandomFileName());

            try {
                using (var fs = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                    if (setOwnerToCurrentUser)
                        FileEx.SetOwnerToCurrentUser(tmp);

                    Save(fs, encoding);
                    fs.Flush(flushToDisk: true);
                }

                if (File.Exists(fullPath))
                    File.Replace(tmp, fullPath, null);
                else
                    File.Move(tmp, fullPath);
            }
            catch {
                try {
                    File.Delete(tmp);
                }
                catch { }
                throw;
            }
        }

        public string Get(string section, string key, string defaultValue) {
            section = section?.Trim();
            key = key.Trim();

            foreach (var sec in Sections(section))
                foreach (var kv in sec.Keys(key))
                    return kv.Value;

            return defaultValue;
        }

        public void Set(string section, string key, string newValue) {
            section = section?.Trim();
            key = key.Trim();
            newValue = newValue.Trim();

            CheckSection(section);
            CheckKey(key);
            CheckValue(newValue);

            var secs = Sections(section);
            if (secs.Any()) {
                bool kvFound = false;
                foreach (var sec in secs) {
                    foreach (var kv in sec.Keys(key)) {
                        kvFound = true;
                        kv.Value = newValue;
                    }
                }

                if (!kvFound)
                    secs.First().AddKeyValue(new KeyValue(key, newValue));
            } else {
                if (NeedsNewline())
                    _sections.Last().Add(new PlainText(""));

                var newSec = new Section(section);
                newSec.Add(new KeyValue(key, newValue));
                _sections.Add(newSec);
            }
        }

        private IEnumerable<Section> Sections(string name) {
            return from sec in _sections
                   where EqualsIgnoreCase(sec.Name, name)
                   select sec;
        }

        private static bool EqualsIgnoreCase(string a, string b) {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        private bool NeedsNewline() {
            var lastSec = _sections.Last();
            if (lastSec.Children.Count == 0)
                return lastSec.Name != null;

            var lastChild = lastSec.Children.Last();
            if (lastChild is PlainText pt)
                return pt.Text.Trim().Length > 0;
            else
                return true;
        }

        private static readonly char[] sectionInvalidChars = "]\r\n".ToArray();
        private static readonly char[] keyInvalidChars = "=\r\n".ToArray();
        private static readonly char[] valueInvalidChars = "\r\n".ToArray();

        private static void CheckSection(string section) {
            if (section == null) return;

            if (section.IndexOfAny(sectionInvalidChars) != -1)
                throw new ArgumentException("セクションには使えない文字です", nameof(section));
        }

        private static void CheckKey(string key) {
            if (key.Length == 0)
                throw new ArgumentException("キーの名前がありません", nameof(key));

            if (key[0] == '[' || key[0] == ';')
                throw new ArgumentException("キーには使えない文字です", nameof(key));

            if (key.IndexOfAny(keyInvalidChars) != -1)
                throw new ArgumentException("キーには使えない文字です", nameof(key));
        }

        private static void CheckValue(string value) {
            if (value.IndexOfAny(valueInvalidChars) != -1)
                throw new ArgumentException("値には使えない文字です", nameof(value));
        }

        class Section {
            public string Name { get; }
            public string Tail { get; }
            public List<SectionChild> Children { get; }

            public Section(string name, string tail = null) {
                Name = name;
                Tail = tail;
                Children = new List<SectionChild>();
            }

            public void Add(SectionChild child) {
                Children.Add(child);
            }

            public void AddKeyValue(KeyValue kv) {
                var last = Children.FindLastIndex(c => c is KeyValue);
                Children.Insert(last + 1, kv);
            }

            public IEnumerable<KeyValue> Keys(string key) {
                return from c in Children
                       where c is KeyValue kv && EqualsIgnoreCase(kv.Key, key)
                       select (KeyValue)c;
            }

            public void Write(StreamWriter sw) {
                if (Name != null)
                    sw.WriteLine($"[{Name}]{Tail}");

                foreach (var child in Children)
                    child.Write(sw);
            }
        }

        abstract class SectionChild {
            public abstract void Write(StreamWriter sw);
        }

        class KeyValue : SectionChild {
            public string Key { get; }
            public string Value { get; set; }

            public KeyValue(string key, string value) {
                Key = key;
                Value = value;
            }

            public override void Write(StreamWriter sw) {
                sw.WriteLine($"{Key}={Value}");
            }
        }

        class PlainText : SectionChild {
            public string Text { get; }

            public PlainText(string s) {
                Text = s;
            }

            public override void Write(StreamWriter sw) {
                sw.WriteLine(Text);
            }
        }
    }
}
