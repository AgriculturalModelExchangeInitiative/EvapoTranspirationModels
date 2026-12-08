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


public class NetRadiationEquilibrium extends FWSimComponent
{
    private FWSimVariable<Double> globalRadiation;
    private FWSimVariable<Double> albedo;
    private FWSimVariable<Double> latentHeat;
    private FWSimVariable<Double> transmissionCoefficient;
    private FWSimVariable<Double> netLongwaveConstant;
    private FWSimVariable<Double> netRadiationEquivalentEvaporation;

    public NetRadiationEquilibrium(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public NetRadiationEquilibrium(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("globalRadiation", "global incident shortwave radiation; STICS trg, protocol SRAD", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", 0.0, 50.0, 10.0, this));
        addVariable(FWSimVariable.createSimVariable("albedo", "surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 1.0, 0.2, this));
        addVariable(FWSimVariable.createSimVariable("latentHeat", "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"MJ kg-1", 2.0, 3.0, 2.5, this));
        addVariable(FWSimVariable.createSimVariable("transmissionCoefficient", "shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 1.0, 0.72, this));
        addVariable(FWSimVariable.createSimVariable("netLongwaveConstant", "constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"MJ m-2 d-1", 0.0, 10.0, 0.9504, this));
        addVariable(FWSimVariable.createSimVariable("netRadiationEquivalentEvaporation", "net radiation expressed as a water depth; STICS rnet in calceeq.f90", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mm d-1", -10.0, 30.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_globalRadiation = globalRadiation.getValue();
        double t_albedo = albedo.getValue();
        double t_latentHeat = latentHeat.getValue();
        double t_transmissionCoefficient = transmissionCoefficient.getValue();
        double t_netLongwaveConstant = netLongwaveConstant.getValue();
        double t_netRadiationEquivalentEvaporation = netRadiationEquivalentEvaporation.getDefault();
        t_netRadiationEquivalentEvaporation = (t_globalRadiation * (1.0d - t_albedo) * t_transmissionCoefficient - t_netLongwaveConstant) / t_latentHeat;
        netRadiationEquivalentEvaporation.setValue(t_netRadiationEquivalentEvaporation, this);
    }

    @Override
    protected void init()
    {
    }
    public HashMap<String, FWSimVariable<?>> fillTestVariables(int aParamIndex, TEST_STATE aDefineOrCheck)
    {
        if(aParamIndex == 0 && aDefineOrCheck == TEST_STATE.DEFINE) //before process
        {
            FWSimVariable.setValue(0.2, iFieldMap.get("NetRadiationEquilibrium.albedo"), this);
            FWSimVariable.setValue(2.5, iFieldMap.get("NetRadiationEquilibrium.latentHeat"), this);
            FWSimVariable.setValue(0.72, iFieldMap.get("NetRadiationEquilibrium.transmissionCoefficient"), this);
            FWSimVariable.setValue(0.9504, iFieldMap.get("NetRadiationEquilibrium.netLongwaveConstant"), this);
            FWSimVariable.setValue(10.0, iFieldMap.get("NetRadiationEquilibrium.globalRadiation"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.9238, iFieldMap.get("NetRadiationEquilibrium.netRadiationEquivalentEvaporation"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new NetRadiationEquilibrium(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}