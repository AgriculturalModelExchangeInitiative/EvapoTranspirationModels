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


public class NetRadiationEquivalentEvaporation extends FWSimComponent
{
    private FWSimVariable<Double> netRadiation;
    private FWSimVariable<Double> latentHeat;
    private FWSimVariable<Double> netRadiationEquivalentEvaporation;

    public NetRadiationEquivalentEvaporation(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public NetRadiationEquivalentEvaporation(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("netRadiation", "net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"MJ m-2 d-1", -20.0, 40.0, 4.8096, this));
        addVariable(FWSimVariable.createSimVariable("latentHeat", "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"MJ kg-1", 2.0, 3.0, 2.5, this));
        addVariable(FWSimVariable.createSimVariable("netRadiationEquivalentEvaporation", "net radiation expressed as a water depth; STICS rnet in calceeq.f90", DATA_TYPE.DOUBLE, CONTENT_TYPE.out,"mm d-1", -10.0, 30.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_netRadiation = netRadiation.getValue();
        double t_latentHeat = latentHeat.getValue();
        double t_netRadiationEquivalentEvaporation = netRadiationEquivalentEvaporation.getDefault();
        t_netRadiationEquivalentEvaporation = t_netRadiation / t_latentHeat;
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
            FWSimVariable.setValue(2.5, iFieldMap.get("NetRadiationEquivalentEvaporation.latentHeat"), this);
            FWSimVariable.setValue(4.8096, iFieldMap.get("NetRadiationEquivalentEvaporation.netRadiation"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.9238, iFieldMap.get("NetRadiationEquivalentEvaporation.netRadiationEquivalentEvaporation"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new NetRadiationEquivalentEvaporation(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}