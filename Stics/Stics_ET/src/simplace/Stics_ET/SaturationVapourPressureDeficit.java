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


public class SaturationVapourPressureDeficit extends FWSimComponent
{
    private FWSimVariable<Double> meanTemperature;
    private FWSimVariable<Double> vapourPressure;
    private FWSimVariable<Double> saturationDeficit;
    private FWSimVariable<Double> saturationVapourPressure;

    public SaturationVapourPressureDeficit(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public SaturationVapourPressureDeficit(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("meanTemperature", "mean air temperature of the day; STICS tmoy, protocol TAVD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"degC", -50.0, 60.0, 15.0, this));
        addVariable(FWSimVariable.createSimVariable("vapourPressure", "vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar", 0.0, 100.0, 10.0, this));
        addVariable(FWSimVariable.createSimVariable("saturationDeficit", "saturation vapour pressure deficit; STICS dsat", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mbar", 0.0, 100.0, 0.0, this));
        addVariable(FWSimVariable.createSimVariable("saturationVapourPressure", "saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mbar", 0.0, 200.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_meanTemperature = meanTemperature.getValue();
        double t_vapourPressure = vapourPressure.getValue();
        double t_saturationDeficit = saturationDeficit.getDefault();
        double t_saturationVapourPressure = saturationVapourPressure.getDefault();
        t_saturationVapourPressure = tvar(t_meanTemperature);
        t_saturationDeficit = Math.max(t_saturationVapourPressure - t_vapourPressure, 0.0d);
        saturationDeficit.setValue(t_saturationDeficit, this);
        saturationVapourPressure.setValue(t_saturationVapourPressure, this);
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
            FWSimVariable.setValue(15.0, iFieldMap.get("SaturationVapourPressureDeficit.meanTemperature"), this);
            FWSimVariable.setValue(10.0, iFieldMap.get("SaturationVapourPressureDeficit.vapourPressure"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(7.0375, iFieldMap.get("SaturationVapourPressureDeficit.saturationDeficit"), this);
            FWSimVariable.setValue(17.0375, iFieldMap.get("SaturationVapourPressureDeficit.saturationVapourPressure"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new SaturationVapourPressureDeficit(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}