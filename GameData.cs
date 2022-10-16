using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PinTime;


namespace Pinball
{
    public class GroupList
    {
        public List<Player> List;
    }

    public class GameData
    {
        public List<Player> Players;
        public List<Machine> Machines;

        public int Groups;
        public int MatchesPP;
        public List<GroupList> GroupPlayers;
        
        public string GameFile;

        public List<Match> GroupMatches;

        public bool GroupPlayDone;
        public List<GroupList> RePlayers;
        public List<RePlayMatch> RePlayMatches;

        public List<GroupList> FinalsPlayers;

        public Random R;

        //different sorting using IFPA ID
        public bool useIFPA = false;

        public void StartNewGame()
        {
            GroupPlayDone = false;
            GameFile = null;
            StartNewGame SNG = new StartNewGame();
            SNG.lNrOfPlayers.Text = "Number of active players: " + ActivePlayers().ToString();

            SNG.ShowDialog();

            if (SNG.DialogResult == DialogResult.OK)
            {
                Groups = (int)(SNG.nudGroups.Value);
                MatchesPP = (int)(SNG.nudMP.Value);

                // Ok, start setting a new game up...

                GroupPlayers = new List<GroupList>();
                if (Players == null) Players = new List<Player>();
                if (Machines == null) Machines = new List<Machine>();
                GroupPlayers = new List<GroupList>();
                GroupMatches = new List<Match>();
                RePlayers = new List<GroupList>();
                RePlayMatches = new List<RePlayMatch>();
                FinalsPlayers = new List<GroupList>();

                //Create one list for each group

                for (int i = 0; i < Groups; i++)
                {
                    GroupList GL = new GroupList();
                    GL.List = new List<Player>();
                    GroupPlayers.Add(GL);
                }
                List<Player> APlayers = new List<Player>(); //Active players

                if (Players == null) return;

                foreach (Player P in Players)
                {
                    P.ReplayScore = 0;
                    P.IndividualPoints = 0;
                    if (P.Active == true) APlayers.Add(P);
                }

                // Make a scrambled player list or use IFPA sorting


                List<Player> Scrambled = new List<Player>();

                List<Player> SortedList = APlayers.OrderBy(o => o.ifpaRanking).ToList();
                //https://stackoverflow.com/questions/3309188/how-to-sort-a-listt-by-a-property-in-the-object

                Random Rand = new Random();
                int index = 0;
                if (APlayers.Count > 0)
                {
                    if (useIFPA)
                    {

                        foreach (Player P in SortedList)
                        {

                            if (Scrambled.Contains(P) == false)
                            {
                                Scrambled.Insert(index, P);
                                index++;
                            }
                        }

                    }
                    else
                    {
                        Scrambled.Add(Players[Rand.Next() % APlayers.Count]);
                        foreach (Player P in APlayers)
                        {
                            if (Scrambled.Contains(P) == false)
                            {
                                Scrambled.Insert(Rand.Next() % Scrambled.Count, P);
                            }
                        }
                    }
                }
                index = 0;

                //Great. Now put these players in the groups.

                int GCount = 0;
                int PCount = 0;
                //Keep track of which way to move in group list
                bool posDirbool = true;
                //used to create pause when changing direction
                int timesCounter = 0;

                if (useIFPA)
                {
                    while (PCount < ActivePlayers())
                    {
                        GroupPlayers[GCount].List.Add(Scrambled[PCount]);
                        PCount++;
                        if (posDirbool && GCount<(Groups-1))
                        {
                            GCount++;
                        }
                        else if (posDirbool==false && GCount>0)
                        {
                            GCount--;
                        }


                        if (GCount==(Groups-1))
                        {
                            
                            timesCounter++;
                            if (timesCounter>1)
                            {
                                posDirbool = false;
                                timesCounter = 0;
                            }
                        }
                        else if (GCount==0)
                        {
                            timesCounter++;
                            if (timesCounter > 1)
                            {
                                posDirbool = true;
                                timesCounter = 0;
                            }
                        }
                        
                        
                    }


                }
                else
                {
                    if (SNG.rbRandom.Checked == true)
                    {
                        while (PCount < ActivePlayers())
                        {
                            GroupPlayers[GCount].List.Add(Scrambled[PCount]);
                            PCount++;
                            GCount = (GCount + 1) % Groups;
                        }
                    }
                    else if(SNG.rbRank.Checked == true)
                    {
                        int way = 1; //Direction
                        int cg = 0; //Current group

                        while (Scrambled.Count > 0)
                        {
                            int lowest = 0;
                            int rank = 1000000;

                            for (int i = 0; i < Scrambled.Count; i++)
                            {
                                int myRank = 0;
                                if (Scrambled[i].ifpaRanking == null)
                                    myRank = 1000000;
                                else if (Scrambled[i].ifpaRanking == 0)
                                    myRank = 1000000;
                                else myRank = (int)Scrambled[i].ifpaRanking;


                                if (myRank < rank)
                                {
                                    rank = (int)(Scrambled[i].ifpaRanking);
                                    lowest = i;
                                }
                            }

                            GroupPlayers[cg].List.Add(Scrambled[lowest]);
                            Scrambled.RemoveAt(lowest);

                            cg += way;
                            if (cg == -1)
                            {
                                way = -way;
                                cg = 0;
                            }
                            if (cg == Groups)
                            {
                                way = -way;
                                cg--;
                            }
                        }
                    }
                }

                //Now set up all group matches to be played.

                GroupMatches = new List<Match>();

                foreach(GroupList L in GroupPlayers)
                {
                    for (int i = 0; i < MatchesPP; i++)
                    {
                        for(int P1 = 0; P1 < L.List.Count(); P1++)
                        //foreach (Player P in L.List)
                        {
                            Player P = L.List[P1];
                            P.isPlaying = false;
                            for(int P2 = P1; P2 < L.List.Count(); P2++)
                            //foreach (Player P2 in L.List)
                            {
                                Player PP = L.List[P2];
                                if (P != PP)
                                {
                                    Match M = new Match();
                                    M.P1 = P;
                                    M.P2 = PP;
                                    if(((i + P1 + P2) & 0x01)  == 0x01)
                                    {
                                        M.P1 = PP;
                                        M.P2 = P;
                                    }
                                    M.PMachine = null;
                                    M.Winner = null;

                                    GroupMatches.Add(M);
                                }
                            }
                        }
                    }
                }

                //Finaly, free all machines.

                foreach(Machine M in Machines)
                {
                    M.Busy = false;
                }
            }
        }

        public int ActivePlayers()
        {
            if (Players == null) return (0);
            int i = 0;
            foreach (Player P in Players)
            {
                if (P.Active == true) i++;
            }

            return i;
        }

        public void SaveCurrentGame()
            //Edit to look for subdir gamefiles. If not found show dialog.
        {
            if (GameFile == null)
            {
                string basedir = AppDomain.CurrentDomain.BaseDirectory;
                string gameFilesDir = basedir + "gamefiles\\";

                if (File.Exists(gameFilesDir+"comp.pin"))
                    {
                        GameFile = gameFilesDir + "comp.pin";
                    }
                else
                { 
                    SaveFileDialog SFD = new SaveFileDialog();

                    SFD.Filter = "pin files (*.pin)|*.pin|All files (*.*)|*.*";
                    SFD.FilterIndex = 1;
                    SFD.RestoreDirectory = true;

                    if (SFD.ShowDialog() == DialogResult.OK)
                    {
                        GameFile = SFD.FileName;
                    }
                }




            }

            if (GameFile != null)
            {
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(this.GetType());
                System.IO.TextWriter writer = new System.IO.StreamWriter(GameFile);
                x.Serialize(writer, this);
                writer.Close();

                try
                {

                    string BackupFileName = "C:\\PinTime_Backups\\" + System.IO.Path.GetFileNameWithoutExtension(GameFile) + "__";
                    BackupFileName += $@"{DateTime.Now.Ticks}.pin";

                    x = new System.Xml.Serialization.XmlSerializer(this.GetType());
                    writer = new System.IO.StreamWriter(BackupFileName);
                    x.Serialize(writer, this);
                    writer.Close();
                }
                catch
                {
                    MessageBox.Show("Could not write backup file. Please create C:\\PinTime_Backups.");
                }

            }
            else
            {
                MessageBox.Show("Could not save file with no file name!");
            }

            
        }

        public GameData LoadCurrentGame()
        {
            OpenFileDialog OFD = new OpenFileDialog();

            OFD.Filter = "pin files (*.pin)|*.pin|All files (*.*)|*.*";
            OFD.FilterIndex = 1;
            OFD.RestoreDirectory = true;

            if (OFD.ShowDialog() == DialogResult.OK)
            {
                GameData myGD;
                System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(this.GetType());
                System.IO.FileStream fs = new System.IO.FileStream(OFD.FileName, System.IO.FileMode.Open);
                System.Xml.XmlReader reader = System.Xml.XmlReader.Create(fs);
                myGD = (GameData)serializer.Deserialize(reader);
                fs.Close();

                //That was the easy part...
                //Now we have to go through all doubles in the lists and make them the same, not different copies.

                for(int i = 0; i < myGD.Groups; i++)
                {
                    for(int j = 0; j < myGD.GroupPlayers[i].List.Count; j++)
                    {
                        foreach(Player P in myGD.Players)
                        {
                            if(P.isSame(myGD.GroupPlayers[i].List[j]))
                            {
                                myGD.GroupPlayers[i].List[j] = P;
                            }
                        }
                    }
                }

                if (myGD.GroupMatches == null) myGD.GroupMatches = new List<Match>();

                for (int i = 0; i < myGD.GroupMatches.Count; i++)
                {
                    foreach (Player P in myGD.Players)
                    {
                        if (myGD.GroupMatches[i].P1.isSame(P) == true) myGD.GroupMatches[i].P1 = P;
                        if (myGD.GroupMatches[i].P2.isSame(P) == true) myGD.GroupMatches[i].P2 = P;
                        if (myGD.GroupMatches[i].Winner != null && myGD.GroupMatches[i].Winner.isSame(P) == true) myGD.GroupMatches[i].Winner = P;
                    }

                    foreach (Machine M in myGD.Machines)
                    {
                        if (myGD.GroupMatches[i].PMachine != null && myGD.GroupMatches[i].PMachine.isSame(M) == true) myGD.GroupMatches[i].PMachine = M;
                    }
                }

                if(myGD.RePlayers == null) myGD.RePlayers = new List<GroupList>();

                foreach(GroupList GL in myGD.RePlayers)
                {
                    for(int i = 0; i < GL.List.Count; i++)
                    {
                        foreach(Player P in myGD.Players)
                        {
                            if (GL.List[i].isSame(P)) GL.List[i] = P;
                        }
                    }
                }

                if (myGD.RePlayMatches == null) myGD.RePlayMatches = new List<RePlayMatch>();

                for(int i = 0; i < myGD.RePlayMatches.Count; i++)
                {
                    foreach(Player P in myGD.Players)
                    {
                        if (myGD.RePlayMatches[i].P1 != null && myGD.RePlayMatches[i].P1.isSame(P) == true) myGD.RePlayMatches[i].P1 = P;
                        if (myGD.RePlayMatches[i].P2 != null && myGD.RePlayMatches[i].P2.isSame(P) == true) myGD.RePlayMatches[i].P2 = P;
                        if (myGD.RePlayMatches[i].P3 != null && myGD.RePlayMatches[i].P3.isSame(P) == true) myGD.RePlayMatches[i].P3 = P;
                        if (myGD.RePlayMatches[i].P4 != null && myGD.RePlayMatches[i].P4.isSame(P) == true) myGD.RePlayMatches[i].P4 = P;
                    }

                    foreach(Machine M in myGD.Machines)
                    {
                        if (myGD.RePlayMatches[i].PMachine.isSame(M) == true) myGD.RePlayMatches[i].PMachine = M;
                    }
                }

                if (myGD.FinalsPlayers == null) myGD.FinalsPlayers = new List<GroupList>();

                foreach(GroupList GL in myGD.FinalsPlayers)
                {
                    for(int i = 0; i < GL.List.Count; i++)
                    {
                        foreach (Player P in myGD.Players)
                        {
                            if (GL.List[i].isSame(P) == true) GL.List[i] = P;
                        }
                    }
                }
                return myGD;
            }

            return null;
        }

        public void SavePlayers()
        {
            System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(Players.GetType());
            System.IO.TextWriter writer = new System.IO.StreamWriter("C:\\ProgramData\\Players.xml");
            x.Serialize(writer, Players);
            writer.Close();
        }

        public void LoadPlayers()
        {
            Players = new List<Player>();
            try
            {
                System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(Players.GetType());
                System.IO.FileStream fs = new System.IO.FileStream("C:\\ProgramData\\Players.xml", System.IO.FileMode.Open);
                System.Xml.XmlReader reader = System.Xml.XmlReader.Create(fs);
                Players = (List<Player>)serializer.Deserialize(reader);
                fs.Close();
            }
            catch
            {
            }
        }

        public void SaveMachines()
        {
            System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(Machines.GetType());
            System.IO.TextWriter writer = new System.IO.StreamWriter("C:\\ProgramData\\Machines.xml");
            x.Serialize(writer, Machines);
            writer.Close();
        }

        public void LoadMachines()
        {
            Machines = new List<Machine>();
            try
            {
                System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(Machines.GetType());
                System.IO.FileStream fs = new System.IO.FileStream("C:\\ProgramData\\Machines.xml", System.IO.FileMode.Open);
                System.Xml.XmlReader reader = System.Xml.XmlReader.Create(fs);
                Machines = (List<Machine>)serializer.Deserialize(reader);
                fs.Close();
            }
            catch
            {
            }
        }

        bool HasPlayedMachineBefore(Player P, Machine M)
        {
            foreach(Match Ma in GroupMatches)
            {
                if ((Ma.P1 == P || Ma.P2 == P) && Ma.PMachine == M) return true;
            }
            return false;
        }

        bool PairHasPlayedMachineBefore(Player P, Player P2, Machine M)
        {
            foreach (Match Ma in GroupMatches)
            {
                if (((Ma.P1 == P && Ma.P2 == P2) || (Ma.P1 == P2) && (Ma.P2 == P)) && Ma.PMachine == M) return true;
            }
            return false;
        }

        public Machine GetMatchMachine(Player P1, Player P2)
        {
            Machine aMachine = null;

            for (int i = 0; i < 100; i++)
            {
                aMachine = GetFreeMachine();
                if ((aMachine != null) && (HasPlayedMachineBefore(P1, aMachine) == false) && (HasPlayedMachineBefore(P2, aMachine) == false)) break;

                ReturnMachine(aMachine);
                aMachine = null;
            }

            if (aMachine == null) //Ok, no free machines that neither has played... Is one free where they did not meet?
            {
                for (int i = 0; i < 100; i++)
                {
                    aMachine = GetFreeMachine();
                    if ((aMachine != null) && (PairHasPlayedMachineBefore(P1, P2, aMachine) == false)) break;

                    ReturnMachine(aMachine);
                    aMachine = null;
                }

                if (aMachine == null) // Nope... Ok, just get one random if there is one free at all.
                {
                    aMachine = GetFreeMachine();
                }
            }

            return aMachine;
        }

        public bool isOutOfOrder(Machine m)
        {
            foreach (Machine M in Machines)
            {
                if (m.LongName == M.LongName && m.ShortName == M.ShortName) return M.OutOfOrder;
            }

            return true;
        }

        public void CheckBrokenMachines()
        {
            //Did a machine break down...?

            if (GroupMatches == null) return;

            for (int i = 0; i < GroupMatches.Count; i++)
            {
                if (GroupMatches[i].Winner == null && GroupMatches[i].PMachine != null)
                {
                    //On-going match. Does it use a now broken game?
                    if (GroupMatches[i].PMachine.OutOfOrder == true)
                    {
                        //Release players to play another game
                        GroupMatches[i].P1.isPlaying = false;
                        GroupMatches[i].P2.isPlaying = false;
                    }
                }
            }
        }

        public void TraverseGame()
        {
            R = new Random();

            if (Players == null) return;

            foreach (Player P in Players)
            {
                P.Points = 0;
                P.DoubleWins = 0;
                P.MatchesLeft = 0;
                P.MatchesPlayed = 0;

                
            }
            
            bool MatchLeft = false;

            //Calculate double wins

            if (GroupMatches == null) return;

            for(int i = 0; i < GroupMatches.Count; i++)
            {
                for(int j = i; j < GroupMatches.Count; j++)
                {
                    if (GroupMatches[i].P1 == GroupMatches[j].P2 && GroupMatches[i].P2 == GroupMatches[j].P1 && GroupMatches[i].Winner != null && GroupMatches[j].Winner != null && GroupMatches[i].Winner == GroupMatches[j].Winner)
                    {
                        GroupMatches[j].Winner.DoubleWins++;
                    }
                }

                if(GroupMatches[i].Winner == null)
                {
                    GroupMatches[i].P1.MatchesLeft++;
                    GroupMatches[i].P2.MatchesLeft++;
                }
                else
                {
                    GroupMatches[i].P1.MatchesPlayed++;
                    GroupMatches[i].P2.MatchesPlayed++;
                }

                if (GroupMatches[i].PMachine != null && GroupMatches[i].Winner == null)
                {
                    if(isOutOfOrder(GroupMatches[i].PMachine) == true)
                    {
                        ReturnMachine(GroupMatches[i].PMachine);
                        GroupMatches[i].PMachine = GetMatchMachine(GroupMatches[i].P1, GroupMatches[i].P2);
                    }
                }
            }

            //Sort matches to get the most needed matches going first!

            GroupMatches.Sort();

            //Go through all group matches
            foreach (Match M in GroupMatches)
            {
                if (M.Winner != null) M.Winner.Points++;

                if (M.P1.isPlaying == false && M.P2.isPlaying == false && M.Winner == null)
                {
                    //Set up a match between these two players
                    Machine aMachine = GetMatchMachine(M.P1, M.P2);
                    
                    if (aMachine != null)
                    {
                        M.PMachine = aMachine;
                        M.P1.isPlaying = true;
                        M.P2.isPlaying = true;
                    }
                }

                if (M.Winner == null) MatchLeft = true;
            }

           //PJ: Listan för finalplayers?

            FinalsPlayers = new List<GroupList>();
            if (GroupPlayers == null) GroupPlayers = new List<GroupList>();

            foreach(GroupList GL in GroupPlayers)
            {
                List<Player> PL = new List<Player>();
                foreach (Player P in GL.List) PL.Add(P);
                PL.Sort();

                int i = 0;
                int j = 0;

                foreach (Player P in PL)
                {
                    if(FinalsPlayers.Count < (j + 1))
                    {
                        GroupList aGL = new GroupList();
                        aGL.List = new List<Player>();
                        FinalsPlayers.Add(aGL);
                    }

                    FinalsPlayers[j].List.Add(P);
                    i++;
                    if(i == 2)
                    {
                        i = 0;
                        j++;
                    }
                }

            }

            if(GroupPlayDone == false && MatchLeft == false) //Done with group play!
            {
                GroupPlayDone = true;
                MessageBox.Show("Group play done!\nNow let's see if replays are needed...");

                foreach (Machine M in Machines) M.Busy = false;
                foreach (Player P in Players) P.IndividualPoints = 0;

                CalculateRePlayers();

                //Try to get rid of some replays by looking at individual scores...
                int j = RePlayers.Count;

                for(int i = 0; i < j; i++)
                {
                    foreach(Player P in RePlayers[i].List)
                    {
                        P.IndividualPoints = 0;
                        foreach(Match M in GroupMatches)
                        {
                            if(M.Winner == P)
                            {
                                Player Opponent = M.P1;
                                if (Opponent == P) Opponent = M.P2;
                                foreach(Player P2 in RePlayers[i].List)
                                {
                                    if (P2 == Opponent) P.IndividualPoints++;
                                }
                            }
                        }
                    }
                }

                //Now we need to calculate replayers again to see if there are any left

                CalculateRePlayers();

                RePlayMatches = new List<RePlayMatch>();
                
                foreach(GroupList GrL in RePlayers)
                {
                    RePlayMatch RPM = null;
                    Machine M = GetFreeMachine();
                    foreach(Player P in GrL.List)
                    {
                        if (RPM == null)
                        {
                            RPM = new RePlayMatch();
                            RPM.PMachine = M;
                        }

                        if (RPM.P1 == null) RPM.P1 = P;
                        else if (RPM.P2 == null) RPM.P2 = P;
                        else if (RPM.P3 == null) RPM.P3 = P;
                        else if (RPM.P4 == null)
                        {
                            RPM.P4 = P;
                            RePlayMatches.Add(RPM);
                            RPM = null;
                        }
                    }
                    if (RPM != null) RePlayMatches.Add(RPM);
                    RPM = null;
                }

            }

            
        }

        public void CalculateRePlayers()
        {
            RePlayers = new List<GroupList>();         
            GroupList GL = null;
   
            foreach (Player P in Players) P.ReplayScore = 0;

            foreach (GroupList GPL in GroupPlayers)
            {
                List<Player> Top = GetPlayerTopList(GPL.List);
                bool LookBack = false;

                for (int i = 1; i < Top.Count(); i++)
                {
                    if (Top[i].CompareTo(Top[i - 1]) == 0) //RePlay needed?
                    {
                        if (LookBack == false)
                        {
                            GL = new GroupList();
                            GL.List = new List<Player>();
                            LookBack = true;
                            GL.List.Add(Top[i - 1]);
                        }
                        GL.List.Add(Top[i]);
                    }
                    else
                    {
                        LookBack = false;
                        if (GL != null)
                        {
                            RePlayers.Add(GL);
                            GL = null;
                        }
                    }
                }
                if (GL != null) RePlayers.Add(GL);
                GL = null;
            }
        }

        public Machine GetFreeMachine()
        {
            List<Machine> FreeMachines = new List<Machine>();

            foreach(Machine M in Machines)
            {
                if(M.Busy == false && M.OutOfOrder == false)
                {
                    FreeMachines.Add(M);
                }
            }

            if (FreeMachines.Count == 0) return null;

            //Random R = new Random();
            Machine Ma = FreeMachines[R.Next() % FreeMachines.Count()];
            Ma.Busy = true;
            return Ma;
        }

        public void ReturnMachine(Machine M)
        {
            if (M == null) return;
            M.Busy = false;
        }

        public List<Player> GetPlayerTopList(List<Player> iL)
        {
            List<Player> PL = new List<Player>();

            foreach(Player P in iL)
            {
                if(P.Active == true)
                {
                    PL.Add(P);
                }
            }

            PL.Sort();
            return PL;
        }

        public int MaxGroupPlayers()
        {
            int Max = 0;

            foreach(GroupList GL in GroupPlayers)
            {
                if (GL.List.Count() > Max) Max = GL.List.Count();
            }

            return Max;
        }
    }
}
