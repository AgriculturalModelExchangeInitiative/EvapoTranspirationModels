public class AMEIRefETplusComponent
{
    
    /// <summary>
    /// Constructor of the AMEIRefETplusComponent component")
    /// </summary>  
    public AMEIRefETplusComponent() { }
    

    //Declaration of the associated strategies
    Radiation _Radiation = new Radiation();
    NetRadiation _NetRadiation = new NetRadiation();
    SaturatedVaporPressure _SaturatedVaporPressure = new SaturatedVaporPressure();
    SaturationVaporPressureDeficit _SaturationVaporPressureDeficit = new SaturationVaporPressureDeficit();
    ReferenceEvapotranspiration _ReferenceEvapotranspiration = new ReferenceEvapotranspiration();

    public double latitude
    {
        get
        {
             return _Radiation.latitude; 
        }
        set
        {
            _Radiation.latitude = value;
        }
    }
    public double reference_albedo
    {
        get
        {
             return _NetRadiation.reference_albedo; 
        }
        set
        {
            _NetRadiation.reference_albedo = value;
        }
    }
    public double height_nn
    {
        get
        {
             return _NetRadiation.height_nn; 
        }
        set
        {
            _NetRadiation.height_nn = value;
            _ReferenceEvapotranspiration.height_nn = value;
        }
    }
    public double latent_heat_of_vaporization
    {
        get
        {
             return _ReferenceEvapotranspiration.latent_heat_of_vaporization; 
        }
        set
        {
            _ReferenceEvapotranspiration.latent_heat_of_vaporization = value;
        }
    }

    public void  CalculateModel(AMEIRefETplusState s, AMEIRefETplusState s1, AMEIRefETplusRate r, AMEIRefETplusAuxiliary a, AMEIRefETplusExogenous ex)
    {
        _Radiation.CalculateModel(s,s1, r, a, ex);
        _SaturatedVaporPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiation.CalculateModel(s,s1, r, a, ex);
        _SaturationVaporPressureDeficit.CalculateModel(s,s1, r, a, ex);
        _ReferenceEvapotranspiration.CalculateModel(s,s1, r, a, ex);
    }
    
    public AMEIRefETplusComponent(AMEIRefETplusComponent toCopy): this() // copy constructor 
    {

        latitude = toCopy.latitude;
        reference_albedo = toCopy.reference_albedo;
        height_nn = toCopy.height_nn;
        latent_heat_of_vaporization = toCopy.latent_heat_of_vaporization;
    }
}