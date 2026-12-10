"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToPriestleyTaylorPotentialET(Step):
    """Map inputs required by PriestleyTaylorPotentialET."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'alphaPT': {'Description': 'Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['alphaPT']"}, 'EquilibriumEvaporation.equilibriumEvaporation': {'Description': 'equilibrium evaporation; STICS eeq', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.equilibrium_evaporation.outputs.equilibriumEvaporation'}}

    def getoutputslist(self):
        return {'PriestleyTaylorPotentialET.alphaPT': {'Description': 'Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['alphaPT']"}, 'PriestleyTaylorPotentialET.equilibriumEvaporation': {'Description': 'equilibrium evaporation; STICS eeq', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.priestley_taylor_potential_e_t.inputs.equilibriumEvaporation'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'equilibrium_evaporation'):
            status.equilibrium_evaporation = Printable()
        model = status.equilibrium_evaporation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'priestley_taylor_potential_e_t'):
            status.priestley_taylor_potential_e_t = Printable()
        model = status.priestley_taylor_potential_e_t
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_std'):
            status.stics_priestley_taylor_std = Printable()
        model = status.stics_priestley_taylor_std
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['alphaPT'] = status.allparameters['alphaPT']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.priestley_taylor_potential_e_t.inputs.equilibriumEvaporation = status.equilibrium_evaporation.outputs.equilibriumEvaporation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.priestley_taylor_potential_e_t.inputs.equilibriumEvaporation = status.equilibrium_evaporation.outputs.equilibriumEvaporation
        return status
