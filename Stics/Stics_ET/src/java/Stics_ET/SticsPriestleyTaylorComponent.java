public class SticsPriestleyTaylorComponent
{
    
    public SticsPriestleyTaylorComponent() { }

    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double getlatentHeat()
    { return _PsychrometricConstantFromLatentHeat.getlatentHeat(); }
    public void setlatentHeat(double _latentHeat){
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    _NetRadiationEquilibrium.setlatentHeat(_latentHeat);
    }

    public double getalbedo()
    { return _NetRadiationEquilibrium.getalbedo(); }
    public void setalbedo(double _albedo){
    _NetRadiationEquilibrium.setalbedo(_albedo);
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
    public void  Calculate_Model(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
        _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
        _NetRadiationEquilibrium.Calculate_Model(s, s1, r, a, ex);
        _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
        _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double latentHeat;
    private double albedo;
    private double transmissionCoefficient;
    private double netLongwaveConstant;
    private double alphaPT;
    public SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent toCopy) // copy constructor 
    {
        this.latentHeat = toCopy.getlatentHeat();
        this.albedo = toCopy.getalbedo();
        this.transmissionCoefficient = toCopy.gettransmissionCoefficient();
        this.netLongwaveConstant = toCopy.getnetLongwaveConstant();
        this.alphaPT = toCopy.getalphaPT();

    }
}