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
class Priestleytaylorpotentialet: public DiscreteTimeDyn {
public:
    Priestleytaylorpotentialet(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        alphaPT = (events.exist("alphaPT")) ? vv::toDouble(events.get("alphaPT")) : 1.26;
        //  Variables gérées par ce composant
        potentialEvapotranspiration.init(this,"potentialEvapotranspiration", events);
        //  Variables gérées par un autre composant
        equilibriumEvaporation.init(this,"equilibriumEvaporation", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Priestleytaylorpotentialet() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        potentialEvapotranspiration = priestley_taylor_from_equilibrium(equilibriumEvaporation(), alphaPT);
    }
private:
    //Variables d'etat
    /**
    * @brief Priestley-Taylor potential evapotranspiration; STICS tetp (mm d-1)
    */
    Var potentialEvapotranspiration;

    //Entrées
    /**
        * @brief equilibrium evaporation; STICS eeq (mm d-1)
        */
    Var equilibriumEvaporation;

    //Paramètres du modele
    /**
    * @brief Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40 ()
    */
    double alphaPT;
    double Priestleytaylorpotentialet:: priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt)
    {
        double res_cyml;
        res_cyml = std::max(equilibrium_evaporation * alpha_pt, 0.0);
        return res_cyml;
    }
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Priestleytaylorpotentialet); // balise specifique VLE