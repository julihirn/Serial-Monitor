using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serial_Monitor.Classes.Step_Programs {
    public class WhileLinkage {
        int start = 0;
        public int Start {
            get { return start; }
        }
        int end = 0;
        public int End {
            get { return end; }
            set { end = value; }
        }
        int depth = 0;
        public int Depth {
            get { return depth; }
            set { depth = value; }
        }
        bool initialised = false;
        public WhileLinkage(int start, int end, int depth) {
            this.start = start;
            this.end = end;
            this.depth = depth;
        }
        public override string? ToString() {
            return "WHILE: Start = " + start.ToString() + ", End: " + end.ToString() + ", Depth: " + depth.ToString();
        }
        bool isInitialised = false;
        public bool IsInitialised {
            get { return isInitialised; }
            set { isInitialised = value; }
        }
        bool isFinalised = false;
        public bool IsFinalised {
            get { return isFinalised; }
            set { isFinalised = value; }
        }
        public void Initialised() {
            isInitialised = true;
        }
        public void Finalised() {
            isFinalised = true;
        }
        public void EndLoop() {
            isFinalised = false;
            isInitialised = false;
        }
        string loopDeclaration = "";
        public string Declaration {
            get { return loopDeclaration; }
            set { loopDeclaration = value; }
        }
        string arguments = "";
        public string Arguments {
            get { return arguments; }
            set { arguments = value; }
        }
    }
}
