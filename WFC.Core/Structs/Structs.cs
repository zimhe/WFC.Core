using System.Text.Json.Serialization;

namespace WFC.Core.Structs
{
    public enum LabelOpeness
    {
        Unset = 0,
        Open = 1,
        Enclose = 2,
    }

    public enum MatchMode
    {
        Equality = 0,
        Consistency = 1,
        Both = 2
    }

    public enum FeatureType
    {
        Numeric = 0,
        Categorical = 1
    }

    public enum Face
    {
        North=0, 
        East=1, 
        South=2, 
        West=3, 
        Up=4, 
        Down=5,
        Unset = -1
    }

    public enum RotationTurns
    {
        R0 = 0,
        R90 = 1,
        R180 = 2,
        R270 = 3
    }

    public enum FlipAxis
    {
        None = 0,
        Horizontal = 1,
        Vertical = 2
    }

    [JsonSerializable(typeof(Label))]
    public class Label
    {

        private static Label _empty;

        public static Label Empty=>_empty??= new Label();

        public string name { get; set; }
        public LabelOpeness openess { get; set; } = LabelOpeness.Unset;
        public MatchMode mode { get; set; } = MatchMode.Equality;
        public List<string> consistencyMap;
        public bool empty_ok = true;

        public Label()
        {
            name = "";
            openess = LabelOpeness.Unset;
            mode = MatchMode.Equality;
            consistencyMap = new List<string>();
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(name);
        }

        public Label(string name, LabelOpeness type, MatchMode mode = MatchMode.Equality)
        {
            this.name = name;
            this.openess = type;
            this.mode = mode;
            consistencyMap = new List<string>();
        }

        public Label Clone()
        {
            Label clone = new Label();
            clone.CopyFrom(this);
            return clone;
        }

  

        public void CopyFrom(Label other)
        {
            name = other.name;
            openess = other.openess;
            mode = other.mode;
            consistencyMap = new List<string>(other.consistencyMap);
            empty_ok = other.empty_ok;
        }

        public bool CheckConsistency(Label otherLabel)
        {
            if (otherLabel.IsEmpty() && this.empty_ok)
            {
                return true;
            }

            return consistencyMap.Contains(otherLabel.name);
        }

        public bool CheckEquality(Label otherLabel)
        {
            if(otherLabel.IsEmpty() && this.empty_ok)
            {
                return true;
            }
            return name == otherLabel.name;
        }
    }

    [JsonSerializable(typeof(LabelMap))]
    public class LabelMap
    {
        public List<Label> labels;
        public LabelMap()
        {
            labels = new List<Label>();
        }

        public bool CompareLabels(string labelA, string labelB)
        {
            Label labA, labB;

            if(string.IsNullOrEmpty(labelA))
            {
                labA = Label.Empty;
            }
            else
            {
                labA = labels.Find(l => l.name == labelA);
            }

            if(string.IsNullOrEmpty(labelB))
            {
                labB = Label.Empty;
            }
            else
            {
                labB = labels.Find(l => l.name == labelB);
            }

            if (labA == null || labB == null)
                return false;
            bool consistencyOk = true;
            bool equalityOk = true;

            if (labA.mode == MatchMode.Consistency || labA.mode == MatchMode.Both)
            {
                consistencyOk = labA.CheckConsistency(labB);
            }
            if (labA.mode == MatchMode.Equality || labA.mode == MatchMode.Both)
            {
                equalityOk = labA.CheckEquality(labB);
            }
            return consistencyOk && equalityOk;
        }

        public bool CompareLabels(Label labelA, Label labelB)
        {
            bool consistencyOk = true;
            bool equalityOk = true;
            if (labelA.mode == MatchMode.Consistency || labelA.mode == MatchMode.Both)
            {
                consistencyOk = labelA.CheckConsistency(labelB);
            }
            if (labelA.mode == MatchMode.Equality || labelA.mode == MatchMode.Both)
            {
                equalityOk = labelA.CheckEquality(labelB);
            }
            return consistencyOk && equalityOk;
        }

        public Label GetLabel(string labelName)
        {
            if (labels == null)
            {
                return null;
            }

            int index = labels.FindIndex(l => l.name == labelName);

            if (index >= 0)
            {
                return labels[index];
            }
            else
            {
                return null;
            }
        }
    }

    [JsonSerializable(typeof(Feature))]
    public class Feature
    {
        public string name { get; set; }
        public double value { get; set; }
        public FeatureType type { get; set; } = FeatureType.Numeric;
        public Feature(string name)
        {
            this.name = name;
        }
    }


    [JsonSerializable(typeof(FeatureMap))]
    public class FeatureMap
    {
        public Dictionary<string, List<string>> consistentMap;
        public FeatureMap()
        {
            consistentMap = new Dictionary<string, List<string>>();
        }
    }

}
