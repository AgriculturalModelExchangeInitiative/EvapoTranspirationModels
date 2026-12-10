public class SticsPriestleyTaylorOriginalComponent
{
    
    public SticsPriestleyTaylorOriginalComponent() { }

    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double getatmosphericPressure()
    { return _PsychrometricConstant.getatmosphericPressure(); }
    public void setatmosphericPressure(double _atmosphericPressure){
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
    }

    public double getalbedo()
    { return _NetRadiationEquilibrium.getalbedo(); }
    public void setalbedo(double _albedo){
    _NetRadiationEquilibrium.setalbedo(_albedo);
    }

    public double getlatentHeat()
    { return _NetRadiationEquilibrium.getlatentHeat(); }
    public void setlatentHeat(double _latentHeat){
    _NetRadiationEquilibrium.setlatentHeat(_latentHeat);
    }

    public double gettransmissionCoefficient()
    { return _NetRadiationEquilibrium.gettransmissionCoefficient(); }
    public void settransmissionCoefficient(double _transmissionCoefficient){
    _NetRadiationEquilibrium.settransmissionCoefficient(_transmissionCoefficient);
    }

    public double getnetLongwaveConstant()
    { return _NetRadiationEquilibrium.getnetLongwaveConstant(); }
    public void setnetLongwaveConstant(double _netLongwaveConstant){
    _NetRadiationEquilibrium.setnetLongwaveConstant(_netLongwaveConstant);
    }

    public double getalphaPT()
    { return _PriestleyTaylorPotentialET.getalphaPT(); }
    public void setalphaPT(double _alphaPT){
    _PriestleyTaylorPotentialET.setalphaPT(_alphaPT);
    }
    public void  Calculate_Model(SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex)
    {
        _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
        _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
        _NetRadiationEquilibrium.Calculate_Model(s, s1, r, a, ex);
        _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
        _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double atmosphericPressure;
    private double albedo;
    private double latentHeat;
    private double transmissionCoefficient;
    private double netLongwaveConstant;
    private double alphaPT;
    public SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent toCopy) // copy constructor 
    {
        this.atmosphericPressure = toCopy.getatmosphericPressure();
        this.albedo = toCopy.getalbedo();
        this.latentHeat = toCopy.getlatentHeat();
        this.transmissionCoefficient = toCopy.gettransmissionCoefficient();
        this.netLongwaveConstant = toCopy.getnetLongwaveConstant();
        this.alphaPT = toCopy.getalphaPT();

    }
}