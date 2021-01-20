using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pinball
{
    public class Player : IComparable
    {
        public string Tag;
        public string Name;
        public int Points;
        public bool Active;
        public bool isPlaying;
        public int DoubleWins;
        public int ReplayScore;
        public int IndividualPoints;
        public int MatchesLeft;
        public int MatchesPlayed;
        public int ifpaID;
        public int? ifpaRanking;

        public bool isSame(Player P)
        {
            if (P.Tag == Tag && P.Name == Name) return true;
            return false;
        }

        public int CompareTo(object o)
        {
            Player P = (Player)o;
            if (Points > P.Points) return -1;
            if (Points < P.Points) return 1;
            if (DoubleWins > P.DoubleWins) return -1;
            if (DoubleWins < P.DoubleWins) return 1;
            if (IndividualPoints > P.IndividualPoints) return -1;
            if (IndividualPoints < P.IndividualPoints) return 1;
            if (ReplayScore > P.ReplayScore) return -1;
            if (ReplayScore < P.ReplayScore) return 1;
            return 0;
        }
    }
}
