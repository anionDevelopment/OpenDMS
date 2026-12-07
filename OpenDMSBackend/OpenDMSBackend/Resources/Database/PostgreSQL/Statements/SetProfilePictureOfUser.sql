insert into "UserProfilePictures"("UserId", "PictureAsBase64", "MimeType", "LastRetrievalMoment")
	values(@UserId, @PictureAsBase64, @MimeType, @LastRetrievalMoment)
	on conflict("UserId") do update set "PictureAsBase64"=@PictureAsBase64, "MimeType"=@MimeType, "LastRetrievalMoment"=@LastRetrievalMoment;
