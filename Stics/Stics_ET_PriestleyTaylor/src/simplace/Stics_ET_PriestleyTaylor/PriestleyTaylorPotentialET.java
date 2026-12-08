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


public class PriestleyTaylorPotentialET extends FWSimComponent
{
    private FWSimVariable<Double> equilibriumEvaporation;
    private FWSimVariable<Double> alphaPT;
    private FWSimVariable<Double> potentialEvapotranspiration;

    public PriestleyTaylorPotentialET(String aName, HashMap<String, FWSimVariable<?>> aFieldMap, HashMap<String, String> aInputMap, Element aSimComponentElement, FWSimVarMap aVarMap, int aOrderNumber)
    {
        super(aName, aFieldMap, aInputMap, aSimComponentElement, aVarMap, aOrderNumber);
    }

    public PriestleyTaylorPotentialET(){
        super();
    }

    @Override
    public HashMap<String, FWSimVariable<?>> createVariables()
    {
        addVariable(FWSimVariable.createSimVariable("equilibriumEvaporation", "equilibrium evaporation; STICS eeq", DATA_TYPE.DOUBLE, CONTENT_TYPE.input,"mm d-1", -10.0, 30.0, 1.2082, this));
        addVariable(FWSimVariable.createSimVariable("alphaPT", "Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40", DATA_TYPE.DOUBLE, CONTENT_TYPE.constant,"", 0.0, 3.0, 1.26, this));
        addVariable(FWSimVariable.createSimVariable("potentialEvapotranspiration", "Priestley-Taylor potential evapotranspiration; STICS tetp", DATA_TYPE.DOUBLE, CONTENT_TYPE.rate,"mm d-1", 0.0, 30.0, 0.0, this));

        return iFieldMap;
    }
    @Override
    protected void process()
    {
        double t_equilibriumEvaporation = equilibriumEvaporation.getValue();
        double t_alphaPT = alphaPT.getValue();
        double t_potentialEvapotranspiration = potentialEvapotranspiration.getDefault();
        t_potentialEvapotranspiration = priestley_taylor_from_equilibrium(t_equilibriumEvaporation, t_alphaPT);
        potentialEvapotranspiration.setValue(t_potentialEvapotranspiration, this);
    }
    public static double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt)
    {
        double res_cyml;
        res_cyml = Math.max(equilibrium_evaporation * alpha_pt, 0.0d);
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
            FWSimVariable.setValue(1.26, iFieldMap.get("PriestleyTaylorPotentialET.alphaPT"), this);
            FWSimVariable.setValue(1.2082, iFieldMap.get("PriestleyTaylorPotentialET.equilibriumEvaporation"), this);
        }
        else if(aParamIndex ==  0 && aDefineOrCheck == TEST_STATE.CHECK) //after process
        {
            FWSimVariable.setValue(1.5223, iFieldMap.get("PriestleyTaylorPotentialET.potentialEvapotranspiration"), this);
        }
        else return null;
        return iFieldMap;
    }

    @Override
    protected FWSimComponent clone(FWSimVarMap aVarMap)
    {
        return new PriestleyTaylorPotentialET(iName, iFieldMap, iInputMap, iSimComponentElement, aVarMap, iOrderNumber);
    }
}