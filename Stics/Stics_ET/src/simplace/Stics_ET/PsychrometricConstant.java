package net.simplace.sim.components.Stics_ET;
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


public class PsychrometricConstant extends FWSimComponent
{
    private FWSimVariable<Double> atmosphericPressure;
    private FWSimVariable<Double> psychrometricConstant;

    public PsychrometricConstant(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public PsychrometricConstant(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("atmosphericPressure", "atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"mbar", 500.0, 1100.0, 1000.0, this));
        addVariable(FWSimVariable.createSimVariable("psychrometricConstant", "psychrometric constant; STICS gamma", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mbar degC-1", 0.0, 1.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_atmosphericPressure = atmosphericPressure.getValue();
        double t_psychrometricConstant = psychrometricConstant.getDefault();
        double PSYCHROMETRIC_AT_REFERENCE_PRESSURE = 0.65;
        double REFERENCE_PRESSURE = 1000.0;
        t_psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE * t_atmosphericPressure / REFERENCE_PRESSURE;
        psychrometricConstant.setValue(t_psychrometricConstant, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(1000.0, iFieldMap.get("PsychrometricConstant.atmosphericPressure"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(0.65, iFieldMap.get("PsychrometricConstant.psychrometricConstant"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new PsychrometricConstant(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}