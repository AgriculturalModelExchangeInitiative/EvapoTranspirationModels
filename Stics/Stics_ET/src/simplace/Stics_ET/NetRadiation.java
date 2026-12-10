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


public class NetRadiation extends FWSimComponent
{
    private FWSimVariable<Double> globalRadiation;
    private FWSimVariable<Double> meanTemperature;
    private FWSimVariable<Double> vapourPressure;
    private FWSimVariable<Double> insolationFraction;
    private FWSimVariable<Double> albedo;
    private FWSimVariable<Double> netLongwaveRadiation;
    private FWSimVariable<Double> netRadiation;

    public NetRadiation(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public NetRadiation(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("globalRadiation", "global incident shortwave radiation; STICS trg, protocol SRAD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", 0.0, 50.0, 10.0, this));
        addVariable(FWSimVariable.createSimVariable("meanTemperature", "mean air temperature of the day; STICS tmoy, protocol TAVD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"degC", -50.0, 60.0, 15.0, this));
        addVariable(FWSimVariable.createSimVariable("vapourPressure", "vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar", 0.0, 100.0, 10.0, this));
        addVariable(FWSimVariable.createSimVariable("insolationFraction", "relative insolation fraction; STICS fracinsol", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"", 0.0, 1.0, 0.5082, this));
        addVariable(FWSimVariable.createSimVariable("albedo", "surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 1.0, 0.2, this));
        addVariable(FWSimVariable.createSimVariable("netLongwaveRadiation", "net outgoing longwave radiation; STICS Rglo", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"MJ m-2 d-1", 0.0, 30.0, 0.0, this));
        addVariable(FWSimVariable.createSimVariable("netRadiation", "net radiation; STICS rnetpen, protocol NETRAD", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"MJ m-2 d-1", -20.0, 40.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_globalRadiation = globalRadiation.getValue();
        double t_meanTemperature = meanTemperature.getValue();
        double t_vapourPressure = vapourPressure.getValue();
        double t_insolationFraction = insolationFraction.getValue();
        double t_albedo = albedo.getValue();
        double t_netLongwaveRadiation = netLongwaveRadiation.getDefault();
        double t_netRadiation = netRadiation.getDefault();
        double STEFAN_BOLTZMANN_DAILY = 4.9e-9;
        double ZERO_CELSIUS_IN_KELVIN = 273.16;
        double CLOUDINESS_OFFSET = 0.1;
        double CLOUDINESS_SLOPE = 0.9;
        double BRUNT_A = 0.56;
        double BRUNT_B = 0.08;
        t_netLongwaveRadiation = STEFAN_BOLTZMANN_DAILY * (Math.pow((t_meanTemperature + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * t_insolationFraction)) * (BRUNT_A - (BRUNT_B * Math.sqrt(t_vapourPressure))));
        t_netRadiation = (1.0d - t_albedo) * t_globalRadiation - t_netLongwaveRadiation;
        netLongwaveRadiation.setValue(t_netLongwaveRadiation, this);
        netRadiation.setValue(t_netRadiation, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(0.2, iFieldMap.get("NetRadiation.albedo"), this);
            FWSimVariable.setValue(10.0, iFieldMap.get("NetRadiation.globalRadiation"), this);
            FWSimVariable.setValue(15.0, iFieldMap.get("NetRadiation.meanTemperature"), this);
            FWSimVariable.setValue(10.0, iFieldMap.get("NetRadiation.vapourPressure"), this);
            FWSimVariable.setValue(0.5082, iFieldMap.get("NetRadiation.insolationFraction"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(2.2184, iFieldMap.get("NetRadiation.netRadiation"), this);
            FWSimVariable.setValue(5.7816, iFieldMap.get("NetRadiation.netLongwaveRadiation"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new NetRadiation(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}