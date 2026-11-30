#include "Radiation.h"
#include "NetRadiation.h"
#include "SaturatedVaporPressure.h"
#include "SaturationVaporPressureDeficit.h"
#include "ReferenceEvapotranspiration.h"

namespace Monica_Reference_Evapotranspiration_plus {
class AMEIRefETplusComponent
{
private:
    double latitude{0};
    double reference_albedo{0};
    double height_nn{0};
    double latent_heat_of_vaporization{0};
public:
    AMEIRefETplusComponent();

    AMEIRefETplusComponent(AMEIRefETplusComponent& copy);

    void Calculate_Model(AMEIRefETplusState &s, AMEIRefETplusState &s1, AMEIRefETplusRate &r, AMEIRefETplusAuxiliary &a, AMEIRefETplusExogenous &ex);

    void Init(AMEIRefETplusState &s, AMEIRefETplusState &s1, AMEIRefETplusRate &r, AMEIRefETplusAuxiliary &a, AMEIRefETplusExogenous &ex);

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