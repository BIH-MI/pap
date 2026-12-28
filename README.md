<p align="center">
  <img src="images/logo.png" width="200" alt="PAP logo">
</p>

# PAP – Project Application Portal

PAP (Projektanfrageportal) is an open-source web application for the governance of access to biomedical data and biospecimens. It enables institutions to use a standardised application and approval procedure for project requests (requests for data and samples) and to document the entire approval process: application, review, committee decision and handover to delivery.

Product page: <https://pap-project.org>

## Installation

See the [installation guide](INSTALLATION.md). For a local test setup, use the [quick start guide](QUICKSTART.md).

## Usage

The [first steps guide](FIRST_STEPS.md) walks you through the main workflows. Answers to common questions are collected in the [FAQ](FAQ.md).

Further documentation:

- [Administration guide](ADMIN_GUIDE.md) (roles, permissions, users, revoking access, interfaces, worker control)
- [How to extend PAP](EXTEND_PAP.md) (tenants, labels, customisation)
- [Environment variable schema](.env.schema.md)
- [Rate limiting](RATE_LIMITING.md)
- [Umami monitoring](UMAMI_MONITORING.md)

## Support

Please contact <projektanfrageportal@charite.de>.

To report a bug or suggest a feature, open an issue using one of the [issue templates](https://github.com/BIH-MI/pap/issues/new/choose):

- **Bug report:** description of the problem, steps to reproduce, expected and actual behaviour, environment
- **Feature request:** description, motivation, use cases
- **Enhancement request:** improvement of an existing function

Security vulnerabilities must not be reported as public issues; see the [security policy](SECURITY.md).

## Contributing

We welcome contributions; please read the [contributing guide](CONTRIBUTING.md) and our [code of conduct](CODE_OF_CONDUCT.md).

## Funding

PAP is developed at the Berlin Institute of Health at Charité – Universitätsmedizin Berlin. This work was funded by the German Federal Ministry of Research, Technology and Space (BMFTR), grant number 01KX2626.

## License

Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file except in compliance with the License. You may obtain a copy of the License at

<http://www.apache.org/licenses/LICENSE-2.0>

Unless required by applicable law or agreed to in writing, software distributed under the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied. See the License for the specific language governing permissions and limitations under the License.

Third-party components and their licences are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Project status

PAP is in production use.
