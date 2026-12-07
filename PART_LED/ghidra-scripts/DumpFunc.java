//@category Rea
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.symbol.Symbol;
import ghidra.program.model.symbol.SymbolIterator;

public class DumpFunc extends GhidraScript {
    private DecompInterface dec;

    @Override
    public void run() throws Exception {
        dec = new DecompInterface();
        dec.openProgram(currentProgram);

        String[] args = getScriptArgs();
        boolean listOnly = args.length > 0
                && (args[0].equals("--list") || args[0].equals("list"));

        if (listOnly) {
            FunctionManager fm = currentProgram.getFunctionManager();
            for (Function f : fm.getFunctions(true)) {
                println(String.format("%-40s %s", f.getName(), f.getEntryPoint()));
            }
            return;
        }

        // args may contain: name=... substrings to search for
        for (String arg : args) {
            if (arg.startsWith("name=")) {
                dumpByName(arg.substring(5));
            } else if (arg.startsWith("grep=")) {
                dumpMatching(arg.substring(5));
            } else if (arg.startsWith("str=")) {
                stringsMatching(arg.substring(4));
            }
        }
    }

    private void stringsMatching(String needle) {
        ghidra.program.model.mem.Memory mem = currentProgram.getMemory();
        ghidra.program.model.listing.Listing lst = currentProgram.getListing();
        int hits = 0;
        for (ghidra.program.model.listing.Data d : lst.getDefinedData(true)) {
            if (d.getValue() == null) continue;
            String v = d.getValue().toString();
            if (v.toLowerCase().contains(needle.toLowerCase())) {
                println(String.format("STR %s: %s", d.getAddress(), v));
                if (++hits > 200) return;
            }
        }
    }

    private void dumpMatching(String needle) {
        FunctionManager fm = currentProgram.getFunctionManager();
        int hits = 0;
        for (Function f : fm.getFunctions(true)) {
            String n = f.getName();
            if (n.contains(needle)) {
                dump(f);
                if (++hits >= 5) return;
            }
        }
    }

    private void dumpByName(String name) {
        FunctionManager fm = currentProgram.getFunctionManager();
        for (Function f : fm.getFunctions(true)) {
            if (f.getName().equals(name)) {
                dump(f);
                return;
            }
        }
        // fall back: symbol lookup
        SymbolIterator it = currentProgram.getSymbolTable().getAllSymbols(true);
        while (it.hasNext()) {
            Symbol s = it.next();
            if (s.getName().equals(name) && s.getAddress() != null) {
                Function f = fm.getFunctionAt(s.getAddress());
                if (f == null) f = fm.getFunctionContaining(s.getAddress());
                if (f != null) { dump(f); return; }
            }
        }
        println("NOT FOUND: " + name);
    }

    private void dump(Function f) {
        println("\n===== FUNC " + f.getName() + " @ " + f.getEntryPoint()
                + "  (calls: " + f.getCalledFunctions(monitor).size() + ") =====");
        DecompileResults res = dec.decompileFunction(f, 90, monitor);
        if (res != null && res.decompileCompleted()) {
            println(res.getDecompiledFunction().getC());
        } else {
            println("DECOMPILE FAILED: " + (res == null ? "null" : res.getErrorMessage()));
        }
    }
}
