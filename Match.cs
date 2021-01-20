using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pinball;

namespace PinTime
{
    public class Match : IComparable
    {
        public Player P1;
        public Player P2;
        public Machine PMachine;
        public Player Winner;

        bool isSame(Match M)
        {
            if (M.P1 == P1 && M.P2 == P2 && M.PMachine == PMachine && M.Winner == Winner) return true;
            return false;
        }

        public int CompareTo(object o)
        {
            Match M = (Match)o;
            int LMatchesLeft;
            int OMatchesLeft;

            LMatchesLeft = P1.MatchesLeft;
            if (P2.MatchesLeft > LMatchesLeft) LMatchesLeft = P2.MatchesLeft;

            OMatchesLeft = M.P1.MatchesLeft;
            if (M.P2.MatchesLeft > OMatchesLeft) OMatchesLeft = M.P2.MatchesLeft;

            if (LMatchesLeft > OMatchesLeft) return -1;
            if (OMatchesLeft > LMatchesLeft) return 1;
            return 0;
        }
    }

    public class RePlayMatch
    {
        public Player P1;
        public Player P2;
        public Player P3;
        public Player P4;
        public Machine PMachine;
        
        bool isSame(RePlayMatch M)
        {
            if (M.P1 == P1 && M.P2 == P2 && M.P3 == P3 && M.P4 == P4 && M.PMachine == PMachine) return true;
            return false;
        }
    }
}
