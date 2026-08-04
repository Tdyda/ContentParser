# ContentParser

Minimal API in C#/.NET for parsing Base64-encoded content sent in a JSON payload.

## Endpoint

`POST /api/v1/parse-content`

Required header:

```http
Content-Type: application/json
```

Request body:

```json
{
  "type": "CSV",
  "content": "..."
}
```

Supported `type` values:

- `CSV`
- `INTERNAL_JSON`

`content` must contain Base64-encoded text. The API decodes it, parses it according to `type`, and returns a unified JSON response:

```json
{
  "status": "success",
  "count": 1,
  "data": []
}
```

Validation errors are returned as `application/problem+json`.

## Run

```bash
dotnet run --project ContentParser.Api
```

## Test

```bash
dotnet test
```

## Sample CSV Base64

```
aWQsbmFtZSxlbWFpbCxhZ2UsY2l0eQoxLEphbiBLb3dhbHNraSxqYW4ua293YWxza2lAZXhhbXBsZS5jb20sMzIsV2Fyc3phd2EKMixBbm5hIE5vd2FrLGFubmEubm93YWtAZXhhbXBsZS5jb20sMjgsR2RhxYRzawozLFBpb3RyIFdpxZtuaWV3c2tpLHBpb3RyLndpc25pZXdza2lAZXhhbXBsZS5jb20sNDEsS3Jha8Ozdwo0LEthdGFyenluYSBXw7NqY2lrLGthdGFyenluYS53b2pjaWtAZXhhbXBsZS5jb20sMzUsV3JvY8WCYXcKNSxNYXJlayBLYW1pxYRza2ksbWFyZWsua2FtaW5za2lAZXhhbXBsZS5jb20sMjYsUG96bmHFhA==
```

## Sample INTERNAL_JSON Base64

```
WwogIHsKICAgICJpZCI6ICIxIiwKICAgICJuYW1lIjogIkphbiBLb3dhbHNraSIsCiAgICAiZW1haWwiOiAiamFuLmtvd2Fsc2tpQGV4YW1wbGUuY29tIiwKICAgICJhZ2UiOiAiMzIiLAogICAgImNpdHkiOiAiV2Fyc3phd2EiCiAgfSwKICB7CiAgICAiaWQiOiAiMiIsCiAgICAibmFtZSI6ICJBbm5hIE5vd2FrIiwKICAgICJlbWFpbCI6ICJhbm5hLm5vd2FrQGV4YW1wbGUuY29tIiwKICAgICJhZ2UiOiAiMjgiLAogICAgImNpdHkiOiAiR2RhxYRzayIKICB9LAogIHsKICAgICJpZCI6ICIzIiwKICAgICJuYW1lIjogIlBpb3RyIFdpxZtuaWV3c2tpIiwKICAgICJlbWFpbCI6ICJwaW90ci53aXNuaWV3c2tpQGV4YW1wbGUuY29tIiwKICAgICJhZ2UiOiAiNDEiLAogICAgImNpdHkiOiAiS3Jha8OzdyIKICB9LAogIHsKICAgICJpZCI6ICI0IiwKICAgICJuYW1lIjogIkthdGFyenluYSBXw7NqY2lrIiwKICAgICJlbWFpbCI6ICJrYXRhcnp5bmEud29qY2lrQGV4YW1wbGUuY29tIiwKICAgICJhZ2UiOiAiMzUiLAogICAgImNpdHkiOiAiV3JvY8WCYXciCiAgfSwKICB7CiAgICAiaWQiOiAiNSIsCiAgICAibmFtZSI6ICJNYXJlayBLYW1pxYRza2kiLAogICAgImVtYWlsIjogIm1hcmVrLmthbWluc2tpQGV4YW1wbGUuY29tIiwKICAgICJhZ2UiOiAiMjYiLAogICAgImNpdHkiOiAiUG96bmHFhCIKICB9Cl0=
```
