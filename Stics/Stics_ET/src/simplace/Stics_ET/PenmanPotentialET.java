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


public class PenmanPotentialET extends FWSimComponent
{
    private FWSimVariable<Double> netRadiation;
    private FWSimVariable<Double> latentHeat;
    private FWSimVariable<Double> slopeVapourPressure;
    private FWSimVariable<Double> psychrometricConstant;
    private FWSimVariable<Double> saturationDeficit;
    private FWSimVariable<Double> windSpeed;
    private FWSimVariable<Double> potentialEvapotranspiration;

    public PenmanPotentialET(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public PenmanPotentialET(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("netRadiation", "net radiation; STICS rnetpen, protocol NETRAD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", -20.0, 40.0, 2.2186, this));
        addVariable(FWSimVariable.createSimVariable("latentHeat", "latent heat of vaporisation; STICS L", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ kg-1", 2.0, 3.0, 2.4655, this));
        addVariable(FWSimVariable.createSimVariable("slopeVapourPressure", "slope of the saturation vapour pressure curve; STICS deltat", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar degC-1", 0.0, 100.0, 1.0975, this));
        addVariable(FWSimVariable.createSimVariable("psychrometricConstant", "psychrometric constant; STICS gamma", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar degC-1", 0.0, 1.0, 0.65, this));
        addVariable(FWSimVariable.createSimVariable("saturationDeficit", "saturation vapour pressure deficit; STICS dsat", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar", 0.0, 100.0, 7.0375, this));
        addVariable(FWSimVariable.createSimVariable("windSpeed", "wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"m s-1", 0.0, 50.0, 2.0, this));
        addVariable(FWSimVariable.createSimVariable("potentialEvapotranspiration", "Penman potential evapotranspiration; STICS etpp", DATA_TYPE.DOUBLE, CONTENT_TYPE.rate,"mm d-1", 0.0, 30.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_netRadiation = netRadiation.getValue();
        double t_latentHeat = latentHeat.getValue();
        double t_slopeVapourPressure = slopeVapourPressure.getValue();
        double t_psychrometricConstant = psychrometricConstant.getValue();
        double t_saturationDeficit = saturationDeficit.getValue();
        double t_windSpeed = windSpeed.getValue();
        double t_potentialEvapotranspiration = potentialEvapotranspiration.getDefault();
        t_potentialEvapotranspiration = penman_from_intermediates(t_netRadiation, t_latentHeat, t_slopeVapourPressure, t_psychrometricConstant, t_saturationDeficit, t_windSpeed);
        potentialEvapotranspiration.setValue(t_potentialEvapotranspiration, this);
    }
    public static double penman_from_intermediates(double net_radiation, double latent_heat, double slope, double psychrometric_constant, double saturation_deficit, double wind_speed)
    {
        double res_cyml;
        double WIND_FUNCTION_OFFSET = 0.26;
        double WIND_FUNCTION_SLOPE = 0.54;
        res_cyml = net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0d + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit);
        res_cyml = Math.max(res_cyml, 0.0d);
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
            FWSimVariable.setValue(2.2186, iFieldMap.get("PenmanPotentialET.netRadiation"), this);
            FWSimVariable.setValue(2.4655, iFieldMap.get("PenmanPotentialET.latentHeat"), this);
            FWSimVariable.setValue(1.0975, iFieldMap.get("PenmanPotentialET.slopeVapourPressure"), this);
            FWSimVariable.setValue(0.65, iFieldMap.get("PenmanPotentialET.psychrometricConstant"), this);
            FWSimVariable.setValue(7.0375, iFieldMap.get("PenmanPotentialET.saturationDeficit"), this);
            FWSimVariable.setValue(2.0, iFieldMap.get("PenmanPotentialET.windSpeed"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.9808, iFieldMap.get("PenmanPotentialET.potentialEvapotranspiration"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new PenmanPotentialET(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}