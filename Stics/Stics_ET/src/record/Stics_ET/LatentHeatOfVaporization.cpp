// @@tagdynamic@@
// @@tagdepends: vle.discrete-time @@endtagdepends

#include <vle/DiscreteTime.hpp>
namespace vd = vle::devs;
namespace vv = vle::value;
// Definition du namespace de la classe du modele
namespace record {
using namespace std;
namespace Sticspriestleytaylorstd {
using namespace vle::discrete_time;
class Latentheatofvaporization: public DiscreteTimeDyn {
public:
    Latentheatofvaporization(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        prescribeLatentHeat = (events.exist("prescribeLatentHeat")) ? vv::toBoolean(events.get("prescribeLatentHeat")) : false;
        latentHeatPrescribed = (events.exist("latentHeatPrescribed")) ? vv::toDouble(events.get("latentHeatPrescribed")) : 2.45;
        //  Variables gérées par ce composant
        latentHeat.init(this,"latentHeat", events);
        //  Variables gérées par un autre composant
        meanTemperature.init(this,"meanTemperature", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Latentheatofvaporization() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0;
        double LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6;
        double JOULE_TO_MEGAJOULE = 1.0e-6;
        if (prescribeLatentHeat)
        {
            latentHeat = latentHeatPrescribed;
        }
        else
        {
            latentHeat = (LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * meanTemperature())) * JOULE_TO_MEGAJOULE;
        }
    }
private:
    //Variables d'etat
    /**
    * @brief latent heat of vaporisation; STICS L (MJ kg-1)
    */
    Var latentHeat;

    //Entrées
    /**
        * @brief mean air temperature of the day; STICS tmoy, protocol TAVD (degC)
        */
    Var meanTemperature;

    //Paramètres du modele
    /**
    * @brief true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does ()
    */
    bool prescribeLatentHeat;
    /**
    * @brief latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 (MJ kg-1)
    */
    double latentHeatPrescribed;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Latentheatofvaporization); // balise specifique VLE