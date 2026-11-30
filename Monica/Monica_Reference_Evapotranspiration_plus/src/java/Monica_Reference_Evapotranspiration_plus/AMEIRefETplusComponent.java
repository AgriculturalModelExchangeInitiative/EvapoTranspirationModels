public class AMEIRefETplusComponent
{
    
    public AMEIRefETplusComponent() { }

    Radiation _Radiation = new Radiation();
    NetRadiation _NetRadiation = new NetRadiation();
    SaturatedVaporPressure _SaturatedVaporPressure = new SaturatedVaporPressure();
    SaturationVaporPressureDeficit _SaturationVaporPressureDeficit = new SaturationVaporPressureDeficit();
    ReferenceEvapotranspiration _ReferenceEvapotranspiration = new ReferenceEvapotranspiration();

    public double getlatitude()
    { return _Radiation.getlatitude(); }
    public void setlatitude(double _latitude){
    _Radiation.setlatitude(_latitude);
    }

    public double getreference_albedo()
    { return _NetRadiation.getreference_albedo(); }
    public void setreference_albedo(double _reference_albedo){
    _NetRadiation.setreference_albedo(_reference_albedo);
    }

    public double getheight_nn()
    { return _NetRadiation.getheight_nn(); }
    public void setheight_nn(double _height_nn){
    _NetRadiation.setheight_nn(_height_nn);
    _ReferenceEvapotranspiration.setheight_nn(_height_nn);
    }

    public double getlatent_heat_of_vaporization()
    { return _ReferenceEvapotranspiration.getlatent_heat_of_vaporization(); }
    public void setlatent_heat_of_vaporization(double _latent_heat_of_vaporization){
    _ReferenceEvapotranspiration.setlatent_heat_of_vaporization(_latent_heat_of_vaporization);
    }
    public void  Calculate_Model(AMEIRefETplusState s, AMEIRefETplusState s1, AMEIRefETplusRate r, AMEIRefETplusAuxiliary a, AMEIRefETplusExogenous ex)
    {
        _Radiation.Calculate_Model(s, s1, r, a, ex);
        _SaturatedVaporPressure.Calculate_Model(s, s1, r, a, ex);
        _NetRadiation.Calculate_Model(s, s1, r, a, ex);
        _SaturationVaporPressureDeficit.Calculate_Model(s, s1, r, a, ex);
        _ReferenceEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
    }
    private double latitude;
    private double reference_albedo;
    private double height_nn;
    private double latent_heat_of_vaporization;
    public AMEIRefETplusComponent(AMEIRefETplusComponent toCopy) // copy constructor 
    {
        this.latitude = toCopy.getlatitude();
        this.reference_albedo = toCopy.getreference_albedo();
        this.height_nn = toCopy.getheight_nn();
        this.latent_heat_of_vaporization = toCopy.getlatent_heat_of_vaporization();

    }
}