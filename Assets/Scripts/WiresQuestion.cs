using System;
using System.Collections.Generic;
using UnityEngine;

namespace Eduzo.Games.Wires.Data
{
    [Serializable]
    public class WiresQuestion
    {
        public string QuestionText;

        [Range(2,4)]
        public int PairCount = 2;

        public List<string> LeftOptions = new List<string>();
        public List<string> RightOptions = new List<string>();
    }
}