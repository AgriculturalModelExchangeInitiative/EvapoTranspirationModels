package net.simplace.sim.components.Stics_ET_PriestleyTaylor;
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


public class EquilibriumEvaporation extends FWSimComponent
{
    private FWSimVariable<Double> slopeVapourPressure;
    private FWSimVariable<Double> psychrometricConstant;
    private FWSimVariable<Double> netRadiationEquivalentEvaporation;
    private FWSimVariable<Double> equilibriumEvaporation;

    public EquilibriumEvaporation(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public EquilibriumEvaporation(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("slopeVapourPressure", "slope of the saturation vapour pressure curve; STICS delt", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar degC-1", 0.0, 100.0, 1.0975, this));
        addVariable(FWSimVariable.createSimVariable("psychrometricConstant", "psychrometric constant; STICS gamma", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mbar degC-1", 0.0, 1.0, 0.65, this));
        addVariable(FWSimVariable.createSimVariable("netRadiationEquivalentEvaporation", "net radiation as a water depth; STICS rnet", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mm d-1", -10.0, 30.0, 1.9238, this));
        addVariable(FWSimVariable.createSimVariable("equilibriumEvaporation", "equilibrium evaporation; STICS eeq", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mm d-1", -10.0, 30.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_slopeVapourPressure = slopeVapourPressure.getValue();
        double t_psychrometricConstant = psychrometricConstant.getValue();
        double t_netRadiationEquivalentEvaporation = netRadiationEquivalentEvaporation.getValue();
        double t_equilibriumEvaporation = equilibriumEvaporation.getDefault();
        t_equilibriumEvaporation = equilibrium_from_intermediates(t_slopeVapourPressure, t_psychrometricConstant, t_netRadiationEquivalentEvaporation);
        equilibriumEvaporation.setValue(t_equilibriumEvaporation, this);
    }
    public static double equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation)
    {
        double res_cyml;
        res_cyml = slope / (slope + psychrometric_constant) * net_radiation;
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
            FWSimVariable.setValue(1.0975, iFieldMap.get("EquilibriumEvaporation.slopeVapourPressure"), this);
            FWSimVariable.setValue(0.65, iFieldMap.get("EquilibriumEvaporation.psychrometricConstant"), this);
            FWSimVariable.setValue(1.9238, iFieldMap.get("EquilibriumEvaporation.netRadiationEquivalentEvaporation"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.2082, iFieldMap.get("EquilibriumEvaporation.equilibriumEvaporation"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new EquilibriumEvaporation(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}