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


public class SlopeSaturationVapourPressure extends FWSimComponent
{
    private FWSimVariable<Double> meanTemperature;
    private FWSimVariable<Double> slopeVapourPressure;

    public SlopeSaturationVapourPressure(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public SlopeSaturationVapourPressure(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("meanTemperature", "mean air temperature of the day; STICS tmoy, protocol TAVD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"degC", -50.0, 60.0, 15.0, this));
        addVariable(FWSimVariable.createSimVariable("slopeVapourPressure", "slope of the saturation vapour pressure curve; STICS delt or deltat", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mbar degC-1", 0.0, 100.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_meanTemperature = meanTemperature.getValue();
        double t_slopeVapourPressure = slopeVapourPressure.getDefault();
        double SLOPE_HALF_INTERVAL = 0.5;
        t_slopeVapourPressure = tvar(t_meanTemperature + SLOPE_HALF_INTERVAL) - tvar(t_meanTemperature - SLOPE_HALF_INTERVAL);
        slopeVapourPressure.setValue(t_slopeVapourPressure, this);
    }
    public static double tvar(double temperature)
    {
        double res_cyml;
        double PI = 3.14159265;
        double DEGREES_PER_HALF_TURN = 180.0;
        double TVAR_SCALE = 6.1070;
        double TVAR_EXPONENT = 8.827;
        double TVAR_TEMPERATURE_DIVISOR = 3.0;
        res_cyml = TVAR_SCALE * Math.pow((1.0d + (Math.sqrt(2.0d) * Math.sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT);
        return res_cyml;
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(15.0, iFieldMap.get("SlopeSaturationVapourPressure.meanTemperature"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.0975, iFieldMap.get("SlopeSaturationVapourPressure.slopeVapourPressure"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new SlopeSaturationVapourPressure(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}