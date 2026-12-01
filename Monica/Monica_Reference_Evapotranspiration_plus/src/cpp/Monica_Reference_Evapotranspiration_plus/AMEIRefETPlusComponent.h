#include "Radiation.h"
#include "NetRadiation.h"
#include "SaturatedVaporPressure.h"
#include "SaturationVaporPressureDeficit.h"
#include "ReferenceEvapotranspiration.h"

namespace Monica_Reference_Evapotranspiration_plus {
class AMEIRefETPlusComponent
{
    private:
        double latitude ;
        double reference_albedo ;
        double height_nn ;
        double latent_heat_of_vaporization ;
    public:
        AMEIRefETPlusComponent();
        AMEIRefETPlusComponent(AMEIRefETPlusComponent& copy);
        void Calculate_Model(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex);
        void Init(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex);
        double getlatitude();
        void setlatitude(double _latitude);
        double getreference_albedo();
        void setreference_albedo(double _reference_albedo);
        double getheight_nn();
        void setheight_nn(double _height_nn);
        double getlatent_heat_of_vaporization();
        void setlatent_heat_of_vaporization(double _latent_heat_of_vaporization);

        Radiation _Radiation;
        NetRadiation _NetRadiation;
        SaturatedVaporPressure _SaturatedVaporPressure;
        SaturationVaporPressureDeficit _SaturationVaporPressureDeficit;
        ReferenceEvapotranspiration _ReferenceEvapotranspiration;

};
}
