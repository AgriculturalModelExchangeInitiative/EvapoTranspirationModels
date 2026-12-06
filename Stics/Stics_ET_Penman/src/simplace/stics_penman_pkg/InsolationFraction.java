package net.simplace.sim.components.stics_penman_pkg;
import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import net.simplace.sim.model.FWSimComponent;
import net.simplace.sim.util.FWSimVarMap;
import net.simplace.sim.util.FWSimVariable;
import net.simplace.sim.util.FWSimVariable.CONTENT_TYPE;
import net.simplace.sim.util.FWSimVariable.DATA_TYPE;
import org.jdom2.Element;


public class InsolationFraction extends FWSimComponent
{
    private FWSimVariable<Double> globalRadiation;
    private FWSimVariable<Double> extraterrestrialRadiation;
    private FWSimVariable<Double> angstromA;
    private FWSimVariable<Double> angstromB;
    private FWSimVariable<Double> insolationFraction;

    public InsolationFraction(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public InsolationFraction(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("globalRadiation", "global incident shortwave radiation; STICS trg, protocol SRAD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", 0.0, 50.0, 10.0, this));
        addVariable(FWSimVariable.createSimVariable("extraterrestrialRadiation", "daily extraterrestrial radiation; STICS rgex", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", 0.0, 60.0, 20.199, this));
        addVariable(FWSimVariable.createSimVariable("angstromA", "offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 1.0, 0.18, this));
        addVariable(FWSimVariable.createSimVariable("angstromB", "slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 1.0, 0.62, this));
        addVariable(FWSimVariable.createSimVariable("insolationFraction", "relative insolation fraction; STICS fracinsol", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"", 0.0, 1.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_globalRadiation = globalRadiation.getValue();
        double t_extraterrestrialRadiation = extraterrestrialRadiation.getValue();
        double t_angstromA = angstromA.getValue();
        double t_angstromB = angstromB.getValue();
        double t_insolationFraction = insolationFraction.getDefault();
        t_insolationFraction = (t_globalRadiation / t_extraterrestrialRadiation - t_angstromA) / t_angstromB;
        t_insolationFraction = Math.max(t_insolationFraction, 0.0d);
        t_insolationFraction = Math.min(t_insolationFraction, 1.0d);
        insolationFraction.setValue(t_insolationFraction, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(0.18, iFieldMap.get("InsolationFraction.angstromA"), this);
            FWSimVariable.setValue(0.62, iFieldMap.get("InsolationFraction.angstromB"), this);
            FWSimVariable.setValue(10.0, iFieldMap.get("InsolationFraction.globalRadiation"), this);
            FWSimVariable.setValue(20.199, iFieldMap.get("InsolationFraction.extraterrestrialRadiation"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(0.5082, iFieldMap.get("InsolationFraction.insolationFraction"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new InsolationFraction(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}