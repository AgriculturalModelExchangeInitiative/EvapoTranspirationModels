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
class Psychrometricconstant: public DiscreteTimeDyn {
public:
    Psychrometricconstant(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        atmosphericPressure = (events.exist("atmosphericPressure")) ? vv::toDouble(events.get("atmosphericPressure")) : 1000.0;
        //  Variables gérées par ce composant
        psychrometricConstant.init(this,"psychrometricConstant", events);
        //  Variables gérées par un autre composant
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Psychrometricconstant() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double PSYCHROMETRIC_AT_REFERENCE_PRESSURE = 0.65;
        double REFERENCE_PRESSURE = 1000.0;
        psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE * atmosphericPressure / REFERENCE_PRESSURE;
    }
private:
    //Variables d'etat
    /**
    * @brief psychrometric constant; STICS gamma (mbar degC-1)
    */
    Var psychrometricConstant;

    //Entrées

    //Paramètres du modele
    /**
    * @brief atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm (mbar)
    */
    double atmosphericPressure;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Psychrometricconstant); // balise specifique VLE